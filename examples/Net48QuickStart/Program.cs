// SecsGemKit 2.0 — Copyright (c) 2026 SecsGemKit. Licensed to Trial Evaluation User (TRIAL). See LICENSE-TRIAL.txt.

using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using Secs.Equipment;
using Secs.Gem;
using Secs.Hsms;

namespace Net48QuickStart;

/// <summary>
/// .NET Framework 4.8 零第三方 SECS 依赖快速接入示例。
/// 默认启动内置回环自检（设备端 SecsEquipment + 模拟主机端 SecsSession），
/// 验证 S1F13/F14 建链、S1F3 查 SV、S6F11 事件上报与 S2F41 远程命令。
/// 传入 <c>--listen 5000</c> 可长期监听指定端口等待外部主机连接。
/// </summary>
internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        Console.WriteLine($"[Net48QuickStart] Runtime: {RuntimeInformation.FrameworkDescription}");
        Console.WriteLine($"[Net48QuickStart] Secs4Net available on net48: {SecsSession.IsSecs4NetSupported}");
        PrintEditionMetadata();

        var listenPort = ParseListenPort(args);
        if (listenPort > 0)
        {
            return await RunServerAsync(listenPort).ConfigureAwait(false);
        }

        return await RunLoopbackSmokeAsync().ConfigureAwait(false);
    }

    private static int ParseListenPort(string[] args)
    {
        for (var i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], "--listen", StringComparison.OrdinalIgnoreCase)
                && int.TryParse(args[i + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out var port)
                && port is >= 1 and <= 65535)
            {
                return port;
            }
        }

        return 0;
    }

    private static async Task<int> RunServerAsync(int port)
    {
        using var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true;
            cts.Cancel();
        };

        await using var equipment = CreateSampleEquipment(port);
        equipment.Trace = line => Console.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] {line}");
        equipment.CommEnable();
        Console.WriteLine($"[Net48QuickStart] 已在 .NET Framework 4.8 原生引擎上监听 127.0.0.1:{port}，按 Ctrl+C 退出...");
        try
        {
            await Task.Delay(Timeout.Infinite, cts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }

        equipment.CommDisable();
        return 0;
    }

    private static async Task<int> RunLoopbackSmokeAsync()
    {
        var port = AllocateFreePort();
        await using var equipment = CreateSampleEquipment(port);

        var commReady = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        equipment.CommunicationStateChanged += (_, e) =>
        {
            if (e.Current == CommunicationState.Communicating)
            {
                commReady.TrySetResult(true);
            }
        };

        var remoteCmdTcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        equipment.RemoteCommandReceived += (_, e) =>
        {
            e.Hcack = Hcack.Ok;
            remoteCmdTcs.TrySetResult(e.CommandName);
        };

        equipment.CommEnable();

        var eventReceived = new TaskCompletionSource<uint>(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var host = new SecsSession(new SecsGemOptions
        {
            Transport = HsmsTransport.Native,
            IpAddress = "127.0.0.1",
            Port = port,
            IsActive = true,
            DeviceId = 1,
            T3 = 5000,
            T5 = 500,
            T6 = 3000,
            T7 = 5000,
            T8 = 3000,
            LinkTestEnabled = false,
        });

        host.Handler = async (ctx, ct) =>
        {
            if (ctx.Message.S == 1 && ctx.Message.F == 13)
            {
                using var rsp = new SecsMessage(1, 14, false)
                {
                    SecsItem = Item.L(Item.B(0), Item.L()),
                };
                await ctx.ReplyAsync(rsp, ct).ConfigureAwait(false);
            }
            else if (ctx.Message.S == 6 && ctx.Message.F == 11)
            {
                var ceid = ctx.Message.SecsItem![1].FirstValue<uint>();
                eventReceived.TrySetResult(ceid);
                using var rsp = new SecsMessage(6, 12, false) { SecsItem = Item.B(0) };
                await ctx.ReplyAsync(rsp, ct).ConfigureAwait(false);
            }
        };

        var selected = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        host.ConnectionStateChanged += (_, state) =>
        {
            if (state == SecsConnectionState.Selected)
            {
                selected.TrySetResult(true);
            }
        };

        await host.StartAsync().ConfigureAwait(false);
        await WaitWithTimeoutAsync(selected.Task, TimeSpan.FromSeconds(5), "HSMS Select").ConfigureAwait(false);
        await WaitWithTimeoutAsync(commReady.Task, TimeSpan.FromSeconds(5), "GEM S1F13/S1F14").ConfigureAwait(false);

        // 1. S1F3 查询状态变量 VID=1001（Temperature）
        using (var s1f3 = new SecsMessage(1, 3, true) { SecsItem = Item.L(Item.U4(1001)) })
        using (var s1f4 = await host.SendAsync(s1f3).ConfigureAwait(false))
        {
            var temp = s1f4.SecsItem![0].FirstValue<double>();
            if (Math.Abs(temp - 42.5) > 0.001)
            {
                throw new InvalidOperationException($"Unexpected S1F4 SV value: {temp}");
            }

            Console.WriteLine($"[PASS] S1F3/S1F4 SV[1001] Temperature = {temp:F1}");
        }

        // 2. 设备侧触发 S6F11 事件上报（CEID=2001）
        await equipment.EventPostAsync(2001).ConfigureAwait(false);
        var ceidReported = await WaitWithTimeoutAsync(eventReceived.Task, TimeSpan.FromSeconds(5), "S6F11").ConfigureAwait(false);
        if (ceidReported != 2001)
        {
            throw new InvalidOperationException($"Unexpected CEID: {ceidReported}");
        }

        Console.WriteLine($"[PASS] S6F11/S6F12 EventReport CEID = {ceidReported}");

        // 3. 主机下发 S2F41 远程命令 START
        using (var s2f41 = new SecsMessage(2, 41, true)
        {
            SecsItem = Item.L(Item.A("START"), Item.L()),
        })
        using (var s2f42 = await host.SendAsync(s2f41).ConfigureAwait(false))
        {
            var hcack = s2f42.SecsItem![0].FirstValue<byte>();
            var receivedCmd = await WaitWithTimeoutAsync(remoteCmdTcs.Task, TimeSpan.FromSeconds(5), "S2F41").ConfigureAwait(false);
            if (hcack != 0 || !string.Equals(receivedCmd, "START", StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Unexpected S2F42 HCACK={hcack}, CMD={receivedCmd}");
            }

            Console.WriteLine($"[PASS] S2F41/S2F42 RemoteCommand = {receivedCmd}, HCACK = {hcack}");
        }

        equipment.CommDisable();
        Console.WriteLine("[Net48QuickStart] ALL CHECKS PASSED on .NET Framework 4.8 (Secs.Hsms Native Engine)!");
        return 0;
    }

    private static SecsEquipment CreateSampleEquipment(int port)
    {
        var equipment = new SecsEquipment();
        equipment.Configure(new SecsGemOptions
        {
            Transport = HsmsTransport.Native,
            IpAddress = "127.0.0.1",
            Port = port,
            IsActive = false,
            DeviceId = 1,
            MdlN = "NET48-EQP",
            SoftRev = "2.0.0",
            T3 = 5000,
            T5 = 500,
            T6 = 3000,
            T7 = 5000,
            T8 = 3000,
            LinkTestEnabled = false,
        });
        equipment.DefineVariable(1001, "Temperature", "F8", VariableClass.SV, 42.5, "C");
        equipment.DefineCollectionEvent(2001, "ProcessStarted");
        equipment.DefineReport(3001, [1001]);
        equipment.LinkEventReports(2001, [3001]);
        equipment.SetControlMode(ControlState.OnlineRemote);
        return equipment;
    }

    private static int AllocateFreePort()
    {
        var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        try
        {
            return ((IPEndPoint)listener.LocalEndpoint).Port;
        }
        finally
        {
            listener.Stop();
        }
    }

    private static async Task<T> WaitWithTimeoutAsync<T>(Task<T> task, TimeSpan timeout, string label)
    {
        var finished = await Task.WhenAny(task, Task.Delay(timeout)).ConfigureAwait(false);
        if (finished != task)
        {
            throw new TimeoutException($"Timed out waiting for {label}.");
        }

        return await task.ConfigureAwait(false);
    }

    private static void PrintEditionMetadata()
    {
        string? edition = null;
        string? trialMinutes = null;
        foreach (var attr in typeof(SecsEquipment).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>())
        {
            if (string.Equals(attr.Key, "Edition", StringComparison.Ordinal))
            {
                edition = attr.Value;
            }
            else if (string.Equals(attr.Key, "TrialMinutes", StringComparison.Ordinal))
            {
                trialMinutes = attr.Value;
            }
        }

        if (!string.IsNullOrWhiteSpace(edition))
        {
            var detail = string.IsNullOrWhiteSpace(trialMinutes) ? "" : $" ({trialMinutes} min limit)";
            Console.WriteLine($"[Net48QuickStart] SecsGemKit Edition: {edition}{detail}");
        }
    }
}
