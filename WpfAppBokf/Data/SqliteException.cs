namespace WpfAppBokf.Data;

public sealed class SqliteException : Exception
{
    public SqliteException(string message) : base(message) { }
}
