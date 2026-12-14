using System.Data;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace WpfAppBokf.Data;

/// <summary>
/// Minimal ADO-like wrapper around the SQLite engine that ships with Windows
/// (winsqlite3.dll). Keeps the application free of external NuGet packages.
/// </summary>
public sealed class Sqlite : IDisposable
{
    private const int SqliteOk = 0;
    private const int SqliteRow = 100;
    private const int SqliteDone = 101;

    private const int SqliteInteger = 1;
    private const int SqliteFloat = 2;
    private const int SqliteText = 3;
    private const int SqliteBlob = 4;
    private const int SqliteNull = 5;

    private const int OpenReadWrite = 0x00000002;
    private const int OpenCreate = 0x00000004;

    private static readonly IntPtr Transient = new(-1);

    private IntPtr _db;

    public string Path { get; }

    public Sqlite(string path)
    {
        Path = path;
        var bytes = Encoding.UTF8.GetBytes(path + "\0");
        var rc = sqlite3_open_v2(bytes, out _db, OpenReadWrite | OpenCreate, IntPtr.Zero);
        if (rc != SqliteOk)
        {
            var msg = ErrorMessage();
            sqlite3_close_v2(_db);
            _db = IntPtr.Zero;
            throw new SqliteException($"Kunde inte öppna databasen '{path}': {msg}");
        }
        sqlite3_busy_timeout(_db, 5000);
    }

    public long LastInsertRowId => sqlite3_last_insert_rowid(_db);

    public int Execute(string sql, params object?[] args)
    {
        var stmt = Prepare(sql);
        try
        {
            Bind(stmt, args);
            int rc;
            do
            {
                rc = sqlite3_step(stmt);
            } while (rc == SqliteRow);
            if (rc != SqliteDone)
                throw Error(sql);
            return sqlite3_changes(_db);
        }
        finally
        {
            sqlite3_finalize(stmt);
        }
    }

    public object? Scalar(string sql, params object?[] args)
    {
        var stmt = Prepare(sql);
        try
        {
            Bind(stmt, args);
            var rc = sqlite3_step(stmt);
            if (rc == SqliteRow)
                return ReadValue(stmt, 0, typeof(object));
            if (rc == SqliteDone)
                return null;
            throw Error(sql);
        }
        finally
        {
            sqlite3_finalize(stmt);
        }
    }

    public DataTable Query(string sql, params object?[] args)
    {
        var stmt = Prepare(sql);
        try
        {
            Bind(stmt, args);
            var table = new DataTable();
            var count = sqlite3_column_count(stmt);
            var types = new Type[count];
            var names = new string[count];
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (var i = 0; i < count; i++)
            {
                var raw = Marshal.PtrToStringUTF8(sqlite3_column_name(stmt, i)) ?? $"Kolumn{i + 1}";
                var name = raw;
                var n = 2;
                while (!seen.Add(name))
                    name = $"{raw}_{n++}";
                names[i] = name;
                var decl = Marshal.PtrToStringUTF8(sqlite3_column_decltype(stmt, i));
                types[i] = MapDeclType(decl);
                table.Columns.Add(name, types[i]);
            }

            int rc;
            while ((rc = sqlite3_step(stmt)) == SqliteRow)
            {
                var row = table.NewRow();
                for (var i = 0; i < count; i++)
                {
                    var v = ReadValue(stmt, i, types[i]);
                    row[i] = v ?? DBNull.Value;
                }
                table.Rows.Add(row);
            }
            if (rc != SqliteDone)
                throw Error(sql);
            return table;
        }
        finally
        {
            sqlite3_finalize(stmt);
        }
    }

    public List<string> Columns(string sql)
    {
        var stmt = Prepare(sql);
        try
        {
            var list = new List<string>();
            var count = sqlite3_column_count(stmt);
            for (var i = 0; i < count; i++)
                list.Add(Marshal.PtrToStringUTF8(sqlite3_column_name(stmt, i)) ?? "");
            return list;
        }
        finally
        {
            sqlite3_finalize(stmt);
        }
    }

    public void BeginTransaction() => Execute("BEGIN");
    public void Commit() => Execute("COMMIT");
    public void Rollback()
    {
        try { Execute("ROLLBACK"); } catch { /* ignore */ }
    }

    private static Type MapDeclType(string? decl)
    {
        if (string.IsNullOrWhiteSpace(decl))
            return typeof(object);
        var d = decl.ToUpperInvariant();
        if (d.Contains("INT")) return typeof(long);
        if (d.Contains("CHAR") || d.Contains("CLOB") || d.Contains("TEXT")) return typeof(string);
        if (d.Contains("BLOB")) return typeof(byte[]);
        if (d.Contains("REAL") || d.Contains("FLOA") || d.Contains("DOUB") || d.Contains("DEC") || d.Contains("NUM"))
            return typeof(double);
        return typeof(object);
    }

    private static object? ReadValue(IntPtr stmt, int index, Type target)
    {
        var type = sqlite3_column_type(stmt, index);
        if (type == SqliteNull)
            return null;
        if (target == typeof(string) || target == typeof(object) && type == SqliteText)
        {
            var ptr = sqlite3_column_text(stmt, index);
            var len = sqlite3_column_bytes(stmt, index);
            return ptr == IntPtr.Zero ? "" : Marshal.PtrToStringUTF8(ptr, len);
        }
        if (target == typeof(long))
        {
            if (type == SqliteFloat) return (long)sqlite3_column_double(stmt, index);
            return sqlite3_column_int64(stmt, index);
        }
        if (target == typeof(double))
        {
            return type == SqliteInteger ? sqlite3_column_int64(stmt, index) : sqlite3_column_double(stmt, index);
        }
        if (target == typeof(byte[]))
        {
            var ptr = sqlite3_column_blob(stmt, index);
            var len = sqlite3_column_bytes(stmt, index);
            var bytes = new byte[len];
            if (len > 0)
                Marshal.Copy(ptr, bytes, 0, len);
            return bytes;
        }
        return type switch
        {
            SqliteInteger => sqlite3_column_int64(stmt, index),
            SqliteFloat => sqlite3_column_double(stmt, index),
            SqliteText => Marshal.PtrToStringUTF8(sqlite3_column_text(stmt, index), sqlite3_column_bytes(stmt, index)),
            SqliteBlob => ReadBlob(stmt, index),
            _ => null
        };
    }

    private static byte[] ReadBlob(IntPtr stmt, int index)
    {
        var len = sqlite3_column_bytes(stmt, index);
        var bytes = new byte[len];
        if (len > 0)
            Marshal.Copy(sqlite3_column_blob(stmt, index), bytes, 0, len);
        return bytes;
    }

    private IntPtr Prepare(string sql)
    {
        if (_db == IntPtr.Zero)
            throw new ObjectDisposedException(nameof(Sqlite));
        var bytes = Encoding.UTF8.GetBytes(sql + "\0");
        var rc = sqlite3_prepare_v2(_db, bytes, -1, out var stmt, IntPtr.Zero);
        if (rc != SqliteOk)
            throw Error(sql);
        return stmt;
    }

    private void Bind(IntPtr stmt, object?[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            var index = i + 1;
            var value = args[i];
            int rc;
            switch (value)
            {
                case null:
                case DBNull:
                    rc = sqlite3_bind_null(stmt, index);
                    break;
                case bool b:
                    rc = sqlite3_bind_int64(stmt, index, b ? 1 : 0);
                    break;
                case byte bt:
                    rc = sqlite3_bind_int64(stmt, index, bt);
                    break;
                case short s:
                    rc = sqlite3_bind_int64(stmt, index, s);
                    break;
                case int n:
                    rc = sqlite3_bind_int64(stmt, index, n);
                    break;
                case long l:
                    rc = sqlite3_bind_int64(stmt, index, l);
                    break;
                case float f:
                    rc = sqlite3_bind_double(stmt, index, f);
                    break;
                case double d:
                    rc = sqlite3_bind_double(stmt, index, d);
                    break;
                case decimal m:
                    rc = sqlite3_bind_double(stmt, index, (double)m);
                    break;
                case DateTime dt:
                    rc = sqlite3_bind_text(stmt, index, Encoding.UTF8.GetBytes(dt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)), -1, Transient);
                    break;
                case byte[] blob:
                    rc = sqlite3_bind_blob(stmt, index, blob, blob.Length, Transient);
                    break;
                default:
                    rc = sqlite3_bind_text(stmt, index, Encoding.UTF8.GetBytes(Convert.ToString(value, CultureInfo.InvariantCulture) ?? ""), -1, Transient);
                    break;
            }
            if (rc != SqliteOk)
                throw new SqliteException($"Fel vid bindning av parameter {index}: {ErrorMessage()}");
        }
    }

    private string ErrorMessage() => Marshal.PtrToStringUTF8(sqlite3_errmsg(_db)) ?? "okänt fel";

    private SqliteException Error(string sql) => new($"{ErrorMessage()}\nSQL: {sql}");

    public void Dispose()
    {
        if (_db != IntPtr.Zero)
        {
            sqlite3_close_v2(_db);
            _db = IntPtr.Zero;
        }
    }

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
    private static extern int sqlite3_open_v2(byte[] filename, out IntPtr db, int flags, IntPtr vfs);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_close_v2(IntPtr db);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_busy_timeout(IntPtr db, int ms);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_prepare_v2(IntPtr db, byte[] sql, int nByte, out IntPtr stmt, IntPtr tail);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_step(IntPtr stmt);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_finalize(IntPtr stmt);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr sqlite3_errmsg(IntPtr db);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_bind_null(IntPtr stmt, int index);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_bind_int64(IntPtr stmt, int index, long value);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_bind_double(IntPtr stmt, int index, double value);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_bind_text(IntPtr stmt, int index, byte[] value, int length, IntPtr destructor);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_bind_blob(IntPtr stmt, int index, byte[] value, int length, IntPtr destructor);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_column_count(IntPtr stmt);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr sqlite3_column_name(IntPtr stmt, int index);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr sqlite3_column_decltype(IntPtr stmt, int index);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_column_type(IntPtr stmt, int index);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern long sqlite3_column_int64(IntPtr stmt, int index);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern double sqlite3_column_double(IntPtr stmt, int index);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr sqlite3_column_text(IntPtr stmt, int index);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr sqlite3_column_blob(IntPtr stmt, int index);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_column_bytes(IntPtr stmt, int index);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern int sqlite3_changes(IntPtr db);

    [DllImport("winsqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
    private static extern long sqlite3_last_insert_rowid(IntPtr db);
}

public sealed class SqliteException : Exception
{
    public SqliteException(string message) : base(message) { }
}
