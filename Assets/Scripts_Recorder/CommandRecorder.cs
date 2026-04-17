using System.Collections.Generic;

public class CommandRecorder
{
    private List<ICommand> _commands = new();
    private int _currentTick = 0;
    private int _seed;
    private int _tickRate;

    public bool IsRecording { get; private set; }

    public void StartRecording(int tickRate, int seed)
    {
        _commands.Clear();
        _tickRate = tickRate;
        _seed = seed;
        _currentTick = 0;
        IsRecording = true;
    }

    public void StopRecording()
    {
        IsRecording = false;
    }

    public void Record(ICommand command)
    {
        if (!IsRecording) return;
        _commands.Add(command);
    }

    public void UpdateTick(int tick)
    {
        _currentTick = tick;
    }

    public ReplayData GetReplayData()
    {
        var data = new ReplayData
        {
            Seed = _seed,
            TickRate = _tickRate,
            Commands = new List<ReplayData.CommandData>()
        };

        foreach (var cmd in _commands)
        {
            data.Commands.Add(new ReplayData.CommandData
            {
                Tick = cmd.Tick,
                Type = cmd.GetType().Name,
                Payload = SerializeCommand(cmd)
            });
        }
        return data;
    }

    private string SerializeCommand(ICommand cmd)
    {
        if (cmd is MoveCommand move)
            return $"{move.VerticalInput}";
        if (cmd is DamageCommand damage)
            return $"{damage.Amount}";
        if (cmd is HealCommand heal)
            return $"{heal.HealAmount}";
        return "";
    }
}