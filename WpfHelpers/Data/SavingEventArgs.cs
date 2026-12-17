using System.Data;

namespace WpfHelpers.Data;

public sealed class SavingEventArgs : EventArgs
{
    public SavingEventArgs(DataRowView row) => Row = row;
    public DataRowView Row { get; }
    public bool Cancel { get; set; }
}
