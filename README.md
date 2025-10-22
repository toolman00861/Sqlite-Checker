# SQLite Checker (WPF)

一个基于 WPF 的轻量级 SQLite 数据查看器与查询工具。目标是提供便捷的本地 SQLite 数据库浏览、结构查看、SQL 查询与结果导出能力，适合开发者与数据分析场景。

## 项目目标
- 便捷打开与管理本地 `.sqlite`/`.db` 文件
- 浏览库、表、索引、视图等结构信息
- 提供 SQL 编辑器（语法高亮、历史、模板）
- 表数据分页查看、筛选与排序
- 查询结果支持导出（CSV/JSON）
- 多标签/多连接管理与最近打开记录
- 直观的 UI 与良好的可用性（支持暗色主题）

## 技术栈
- .NET 8 / C#
- WPF (Windows Presentation Foundation)
- 数据访问：Microsoft.Data.Sqlite
- MVVM：可选使用 CommunityToolkit.Mvvm（后续引入）

## 架构设计（MVVM）
- View（XAML）：界面与交互元素（窗口、页面、控件）
- ViewModel：状态、命令、数据绑定与行为逻辑
- Model/Services：数据模型与服务（SQLite 连接、查询执行、导出、设置存储）

典型调用链：
- 用户操作 → View 触发 Command → ViewModel 执行业务 → Services 访问 SQLite → ViewModel 更新状态 → View 通过绑定刷新 UI。

## 初始项目结构
```
Sqlite-Checker/
├─ README.md
├─ .gitignore
├─ SqliteChecker.sln
└─ src/
   └─ SqliteChecker/
      ├─ SqliteChecker.csproj
      ├─ App.xaml
      ├─ App.xaml.cs
      ├─ MainWindow.xaml
      ├─ MainWindow.xaml.cs
      └─ (后续将添加 Views / ViewModels / Services / Assets 等)
```

## 开发环境
- Windows 10/11
- .NET SDK 8.0+
- Visual Studio 2022 / Rider / VS Code（C# 扩展）

## 快速开始
1. 安装 .NET 8 SDK
2. 在项目根目录执行：
   ```bash
   dotnet restore
   dotnet build
   dotnet run --project src/SqliteChecker/SqliteChecker.csproj
   ```
3. 使用 Visual Studio 打开 `SqliteChecker.sln` 进行开发与调试

## 路线图
- v0.1 项目骨架与主窗口、基础构建与运行
- v0.2 引入 MVVM 框架与基础导航结构
- v0.3 SQLite 连接管理与表结构浏览
- v0.4 SQL 编辑器与结果表格（分页、排序、筛选）
- v0.5 导出功能（CSV/JSON）、最近文件与设置（主题、分页大小）

## 代码规范与约定
- 遵循 MVVM，避免在 View 中写业务逻辑
- 异步优先（避免 UI 阻塞）
- 封装数据库访问，隔离 UI 与数据层
- 使用 `INotifyPropertyChanged` 或 MVVM 框架的可观察属性

## 贡献
欢迎提交 Issue 与 PR：
- 提交前请确保通过编译与基本运行
- 保持代码风格与现有结构一致
- 对新增功能补充必要文档或注释

## 许可
本项目暂未指定许可证，后续将根据需要添加。