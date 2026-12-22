using System.Data;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WpfAppBokf.Controls;
using WpfAppBokf.Views;

namespace WpfFormsTests;

[TestClass]
public sealed class GridComboColumnFactoryTests
{
    [TestMethod]
    public void Create_UsesBoundColumnAndBindsTheFormField()
    {
        RunOnSta(() =>
        {
            var lookup = new DataTable();
            lookup.Columns.Add("Konto", typeof(long));
            lookup.Columns.Add("Benamning", typeof(string));
            lookup.Rows.Add(1930L, "Företagskonto");
            var control = new ControlModel { BoundColumn = 1, Width = 900 };
            var boundColumn = new DataColumn("Kostnadsstalle", typeof(string));

            var column = GridComboColumnFactory.Create(control, boundColumn, lookup, "Kostnadsställe");

            Assert.AreEqual("Kostnadsställe", column.Header);
            Assert.AreEqual("Konto", column.SelectedValuePath);
            Assert.AreEqual("[Kostnadsstalle]", ((Binding)column.SelectedValueBinding).Path.Path);
            Assert.AreEqual(60, column.Width.Value);
            Assert.IsFalse(column.IsReadOnly);
        });
    }

    [TestMethod]
    public void Create_DisplaysAllLookupColumnsSeparatedByDash()
    {
        RunOnSta(() =>
        {
            var lookup = new DataTable();
            lookup.Columns.Add("Kod", typeof(string));
            lookup.Columns.Add("Beskrivning", typeof(string));
            lookup.Columns.Add("Avdelning", typeof(string));
            lookup.Rows.Add("  K1  ", "Resor", "Ekonomi");
            lookup.Rows.Add("K2", DBNull.Value, "  ");

            var column = GridComboColumnFactory.Create(
                new ControlModel { BoundColumn = 1, Width = 1800 },
                new DataColumn("Kostnadsstalle", typeof(string)), lookup, "Kostnadsställe");

            string displayField = column.DisplayMemberPath;
            Assert.AreEqual("K1 - Resor - Ekonomi", lookup.Rows[0][displayField]);
            Assert.AreEqual("K2", lookup.Rows[1][displayField]);
            Assert.AreEqual(120, column.Width.Value);
        });
    }

    [TestMethod]
    public void Create_ClampsBoundColumnAndAvoidsDisplayFieldNameCollision()
    {
        RunOnSta(() =>
        {
            var lookup = new DataTable();
            lookup.Columns.Add("Value", typeof(int));
            lookup.Columns.Add("__DbComboDisplayText", typeof(string));
            lookup.Rows.Add(1, "Original");
            var control = new ControlModel { BoundColumn = 99, Locked = true, Width = 1200 };

            var column = GridComboColumnFactory.Create(
                control, new DataColumn("BoundValue", typeof(int)), lookup, "Lookup");

            Assert.AreEqual("__DbComboDisplayText", column.SelectedValuePath);
            Assert.AreEqual("__DbComboDisplayText2", column.DisplayMemberPath);
            Assert.AreEqual("1 - Original", lookup.Rows[0][column.DisplayMemberPath]);
            Assert.IsTrue(column.IsReadOnly);
            Assert.AreEqual(80, column.Width.Value);
        });
    }

    private static void RunOnSta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception ex) { failure = ex; }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure != null)
            ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
