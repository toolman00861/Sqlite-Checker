using System.Configuration;
using System.Data;
using System.Windows;

namespace SqliteChecker;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        // 初始化 SQLitePCL 打包的原生库，避免运行时加载失败
        SQLitePCL.Batteries_V2.Init();
    }
}

