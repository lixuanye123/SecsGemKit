# SecsGemKit 2.0 Trial Examples

本目录包含面向业务侧的最小 C# 接入示例工程（**不包含任何核心协议栈源码**）：

- `Net48QuickStart/`：`.NET Framework 4.8` 零第三方 SECS 依赖回环与监听示例（验证 `S1F13/F14`、`S1F3/F4`、`S6F11/F12`、`S2F41/F42`）。
- `QuickStart/`：`.NET 10` 三层解耦接入示例，支持交互控制台与 `--host`（`Microsoft.Extensions.Hosting` + DI + `ILogger`）模式。
- `config/`：通用示例 CSV 数据字典模板（`SV.csv`、`EC.csv`、`Event.csv`、`Alarm.csv`、`ReportVid.csv`、`EventReport.csv`）。

## 如何编译运行

本公开仓库不包含二进制 DLL 与核心源码。请先从 [GitHub Releases](https://github.com/lixuanye123/SecsGemKit/releases) 下载 **`SecsGemKit-Trial-2.0.0-win-x64.zip`**（免装环境完整包）或 **`SecsGemKit-Trial-2.0.0.zip`**（轻量包）并解压：

1. 直接在解压后的 `SecsGemKit-Trial-2.0.0/` 目录中运行自带的 `examples/Net48QuickStart` 与 `examples/QuickStart`（已配齐 `lib/` 与 `nuget/`）：
   ```powershell
   dotnet run --project examples/Net48QuickStart/Net48QuickStart.csproj -c Release
   dotnet run --project examples/QuickStart/QuickStart.csproj -c Release
   ```
2. 或将下载包内的 `lib/` 目录复制到本仓库根目录后再运行 `examples/` 下的工程。
