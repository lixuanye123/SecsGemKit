// SecsGemKit 2.0 — Copyright (c) 2026 SecsGemKit. Licensed to Trial Evaluation User (TRIAL). See LICENSE-TRIAL.txt.

// 最小三层接入示例：对应docs/开发手册.md 第 8 章。
// 架构拆分为：会话层（Secs.Gem.SecsSession） -> 状态机与协议层（Secs.Equipment / GemController） -> 业务模块（SampleMachineAdapter）+ 机型字典（config/ModelA）。
// 新增机型时，只需新增一套 config/<ModelName>/*.csv 和一个业务模块类，无需复制任何 HSMS/GEM 握手代码。
//
// 运行方式：
//   1. 交互控制台模式：dotnet run --project examples/QuickStart
//   2. Generic Host + DI + ILogger 模式：dotnet run --project examples/QuickStart -- --host
// 然后运行配套的 HostSimulator（默认主动连接 127.0.0.1:5000，DeviceId 0）即可完成联调与验收。
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using QuickStart;
using Secs.Equipment;
using Secs.Equipment.Hosting;
using Secs.Gem;

try
{
    Console.OutputEncoding = Encoding.UTF8;
}
catch
{
}

PrintRuntimeAndEditionBanner();

var useHost = args.Any(static a => a.Equals("--host", StringComparison.OrdinalIgnoreCase));
var modelName = args.FirstOrDefault(static a => !a.StartsWith('-')) ?? "ModelA";
var csvDirectory = Path.Combine(AppContext.BaseDirectory, "config", modelName);
if (!Directory.Exists(csvDirectory))
{
    csvDirectory = Path.Combine(AppContext.BaseDirectory, "csv");
}

var recipeDirectory = Path.Combine(AppContext.BaseDirectory, "recipes");
Directory.CreateDirectory(recipeDirectory);

if (useHost)
{
    var builder = Host.CreateApplicationBuilder(args);
    builder.Logging.SetMinimumLevel(LogLevel.Debug);
    builder.Services.AddSecsEquipment(
        options => ConfigureOptions(options),
        csvDirectory: csvDirectory,
        configureEquipment: eqp =>
        {
            eqp.SetRecipeDirectory(recipeDirectory, extension: ".rcp");
            eqp.PpAllowHostDownload = true;
            new SampleMachineAdapter(eqp).Attach();
            eqp.SetControlMode(ControlState.OnlineRemote);
        });

    using var host = builder.Build();
    Console.WriteLine($"QuickStart (--host Generic Host 模式) 启动，机型：{modelName}，监听 127.0.0.1:5000，按 Ctrl+C 退出。");
    await host.RunAsync();
    return;
}

// 1. 初始化会话与状态机层（只配置连接参数、超时、链路测试与日志目录）
await using var equipment = new SecsEquipment();
var standaloneOptions = new SecsGemOptions();
ConfigureOptions(standaloneOptions);
equipment.Configure(standaloneOptions);

// 2. 加载当前机型的数据字典（CSV）与程式目录
equipment.LoadCsv(csvDirectory);
equipment.SetRecipeDirectory(recipeDirectory, extension: ".rcp");
equipment.PpAllowHostDownload = true;

// 3. 挂载业务模块（业务代码与协议握手完全解耦）
var machine = new SampleMachineAdapter(equipment);
machine.Attach();

// 4. 设定初始控制态并启用通信
equipment.SetControlMode(ControlState.OnlineRemote);
equipment.CommEnable();

Console.WriteLine($"QuickStart 已启动（机型配置：{modelName}，监听 127.0.0.1:5000，DeviceId=0；加 --host 可演示 DI/HostedService 模式）。");
Console.WriteLine("按键操作：[O] Offline  [L] OnlineLocal  [R] OnlineRemote  [E] 上报 LotStart 事件  [A] 置位/清除报警  [S] 打印三层状态  [Q] 退出");

while (true)
{
    var key = NextKey();
    if (key == 'q')
    {
        break;
    }

    switch (key)
    {
        case 'o':
            equipment.SetControlMode(ControlState.EquipmentOffline);
            break;
        case 'l':
            equipment.SetControlMode(ControlState.OnlineLocal);
            break;
        case 'r':
            equipment.SetControlMode(ControlState.OnlineRemote);
            break;
        case 'e':
            await machine.TriggerLotStartAsync();
            break;
        case 'a':
            await machine.ToggleDoorAlarmAsync();
            break;
        case 's':
            Console.WriteLine($"[当前状态] HSMS={equipment.ConnectionState} | GEM通信={equipment.CommunicationState} | 控制态={equipment.ControlState}");
            break;
    }
}

static void ConfigureOptions(SecsGemOptions options)
{
    options.IpAddress = "127.0.0.1";
    options.Port = 5000;
    options.IsActive = false;
    options.DeviceId = 0;
    options.MdlN = "MODEL_A";
    options.SoftRev = "1.0.0";
    options.LinkTestEnabled = true;
    options.LinkTestInterval = 10000;
    options.RejectRemoteCommandsInLocal = true;
    options.ControlStateOfflineCeid = 1;
    options.ControlStateLocalCeid = 2;
    options.ControlStateRemoteCeid = 3;
    options.LogDirectory = Path.Combine(AppContext.BaseDirectory, "logs");
}

static char NextKey() => char.ToLowerInvariant(Console.IsInputRedirected
    ? (Console.ReadLine() is { Length: > 0 } line ? line[0] : 'q')
    : Console.ReadKey(intercept: true).KeyChar);

static void PrintRuntimeAndEditionBanner()
{
    var metas = typeof(SecsEquipment).Assembly
        .GetCustomAttributes<AssemblyMetadataAttribute>()
        .ToDictionary(static m => m.Key, static m => m.Value ?? "", StringComparer.Ordinal);
    var edition = metas.TryGetValue("Edition", out var ed) && !string.IsNullOrEmpty(ed)
        ? (metas.TryGetValue("TrialMinutes", out var mins) && !string.IsNullOrEmpty(mins)
            ? $"{ed} ({mins} min monotonic per-process limit)"
            : ed)
        : "Commercial (Unlimited)";

    Console.WriteLine($"[QuickStart] Runtime: {RuntimeInformation.FrameworkDescription}");
    Console.WriteLine($"[QuickStart] SecsGemKit Edition: {edition}");
}
