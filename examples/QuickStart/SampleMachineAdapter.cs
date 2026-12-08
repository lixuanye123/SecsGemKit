// SecsGemKit 2.0 — Copyright (c) 2026 SecsGemKit. Licensed to Trial Evaluation User (TRIAL). See LICENSE-TRIAL.txt.

using Secs.Equipment;
using Secs.Gem;

namespace QuickStart;

/// <summary>
/// 业务层示例：只负责把本机型的工艺状态、远程命令、报警和事件接到 SecsEquipment，
/// 不写任何 HSMS 连接、Select/Separate、S1F13/F14 握手或状态机流转代码。
/// 新机型复用时，只需新增一个类似的业务模块类并配一套 CSV 字典目录即可。
/// </summary>
internal sealed class SampleMachineAdapter
{
    public const uint SvLotCount = 100;
    public const uint SvCurrentRecipe = 101;
    public const uint SvChamberTemp = 102;
    public const uint SvControlState = 103;
    public const uint SvProcessState = 200;
    public const uint DvLotId = 201;

    public const uint CeProcessStateChange = 10;
    public const uint CeLotStart = 11;
    public const uint CeLotComplete = 12;

    public const uint AlDoorOpen = 1;

    private readonly SecsEquipment _equipment;
    private uint _lotCount;
    private uint _processState;
    private bool _alarmActive;

    public SampleMachineAdapter(SecsEquipment equipment)
    {
        _equipment = equipment;
    }

    public void Attach()
    {
        // 1. 订阅三层独立状态（HSMS 链路 / GEM 通信 / GEM 控制态）
        _equipment.ConnectionStateChanged += (_, e) =>
            Console.WriteLine($"[HSMS 链路] {e.Previous} -> {e.Current}");

        _equipment.CommunicationStateChanged += (_, e) =>
            Console.WriteLine($"[GEM 通信] {e.Previous} -> {e.Current}");

        _equipment.ControlStateChanged += (_, e) =>
        {
            Console.WriteLine($"[GEM 控制] {e.Previous} -> {e.Current}");
            SyncControlState(e.Current);
        };

        // 2. 订阅状态门控后的远程命令（通过拒绝事件可同时拿到 HCACK 与当前控制态）
        _equipment.RemoteCommandRejected += (_, e) =>
            Console.WriteLine($"[命令拒绝] {e.CommandName} HCACK={e.Hcack} 当前态={e.ControlState}（{e.Reason}）");

        _equipment.RemoteCommandReceived += OnRemoteCommand;

        // 3. 订阅终端消息、对时与故障通知
        _equipment.TerminalMessageReceived += (_, e) =>
            Console.WriteLine($"[终端消息] TID={e.Tid} Text={e.Text}");

        _equipment.ClockSetRequested += (_, e) =>
        {
            e.Accept = e.Parsed is not null;
            Console.WriteLine($"[主机对时] Time={e.Time} Accept={e.Accept}");
        };

        _equipment.Faulted += (_, e) =>
            Console.Error.WriteLine($"[会话故障] {e.Operation}: {e.Exception.Message}");

        SyncControlState(_equipment.ControlState);
    }

    public async Task TriggerLotStartAsync()
    {
        _lotCount++;
        _processState = 1;
        _equipment.VariableSet(DvLotId, $"LOT-{DateTime.Now:HHmmss}");
        _equipment.VariableSet(SvLotCount, _lotCount);
        _equipment.VariableSet(SvChamberTemp, 250.5f);
        _equipment.VariableSet(SvProcessState, _processState);

        var lotSent = await _equipment.EventPostAsync(CeLotStart).ConfigureAwait(false);
        var stateSent = await _equipment.EventPostAsync(CeProcessStateChange).ConfigureAwait(false);
        Console.WriteLine($"[业务上报] LotStart={lotSent}, ProcessStateChange={stateSent}（当前状态：HSMS={_equipment.ConnectionState}, Comm={_equipment.CommunicationState}, Control={_equipment.ControlState}）");
    }

    public async Task ToggleDoorAlarmAsync()
    {
        _alarmActive = !_alarmActive;
        var sent = _alarmActive
            ? await _equipment.AlarmSetAsync(AlDoorOpen).ConfigureAwait(false)
            : await _equipment.AlarmClearAsync(AlDoorOpen).ConfigureAwait(false);
        Console.WriteLine($"[报警{(_alarmActive ? "置位" : "清除")}] ALID={AlDoorOpen} Sent={sent}");
    }

    private void OnRemoteCommand(object? sender, RemoteCommandEventArgs command)
    {
        if (command.CommandName.Equals("ONLINESTATE", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var args = string.Join(", ", command.Parameters.Select(p => $"{p.Name}={p.Value}"));
        switch (command.CommandName.ToUpperInvariant())
        {
            case "PP-SELECT":
            {
                var ppid = command.Parameters.FirstOrDefault(p => p.Name.Equals("PPID", StringComparison.OrdinalIgnoreCase))?.Value?.ToString();
                if (string.IsNullOrWhiteSpace(ppid))
                {
                    command.Hcack = Hcack.ParameterInvalid;
                }
                else
                {
                    command.Hcack = Hcack.Ok;
                    _equipment.VariableSet(SvCurrentRecipe, ppid);
                }

                break;
            }

            case "START":
                command.Hcack = Hcack.Ok;
                _ = Task.Run(TriggerLotStartAsync);
                break;

            case "STOP":
                command.Hcack = Hcack.Ok;
                _processState = 0;
                _equipment.VariableSet(SvProcessState, _processState);
                _ = Task.Run(async () => await _equipment.EventPostAsync(CeProcessStateChange).ConfigureAwait(false));
                break;

            default:
                command.Hcack = Hcack.InvalidCommand;
                break;
        }

        Console.WriteLine($"[远程命令] {command.CommandName}({args}) -> HCACK={command.Hcack}（当前态={command.ControlState}）");
    }

    private void SyncControlState(ControlState state)
    {
        try
        {
            _equipment.VariableSet(SvControlState, state.ToString());
        }
        catch (Exception ex) when (ex is KeyNotFoundException or ArgumentException or InvalidOperationException)
        {
        }
    }
}
