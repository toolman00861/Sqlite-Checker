using Microsoft.Win32;

namespace SqliteChecker.Services;

public class DialogService : IDialogService
{
    public string? OpenDatabaseFile()
    {
        var dialog = new OpenFileDialog
        {
            Title = "选择 SQLite 数据库文件",
            Filter = "SQLite 数据库 (*.sqlite;*.db)|*.sqlite;*.db|所有文件 (*.*)|*.*",
            Multiselect = false,
            CheckFileExists = true
        };
        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}