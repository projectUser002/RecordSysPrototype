using System.Collections.Generic;

public class ReplayPlayer
{
    private ReplayData _data;
    public ReplayData ReplayData => _data;
    private int _currentTick = 0;
    private bool _isPlaying = false;
    private Dictionary<int, List<ICommand>> _commandsByTick;

    public bool IsPlaying => _isPlaying;

    public void Load(ReplayData data)
    {
        _data = data;
        _commandsByTick = new Dictionary<int, List<ICommand>>();

        foreach (var cmdData in data.Commands)
        {
            ICommand cmd = DeserializeCommand(cmdData);
            if (cmd == null) continue;

            if (!_commandsByTick.ContainsKey(cmd.Tick))
                _commandsByTick[cmd.Tick] = new List<ICommand>();
            _commandsByTick[cmd.Tick].Add(cmd);
        }
    }

    public void Play()
    {
        _currentTick = 0;
        _isPlaying = true;
    }

    public void UpdateTick(int tick)
    {
        if (!_isPlaying) return;
        _currentTick = tick;

        if (_commandsByTick.TryGetValue(_currentTick, out var commands))
        {
            foreach (var cmd in commands)
            {
                cmd.Execute();
            }
        }
    }

    private ICommand DeserializeCommand(ReplayData.CommandData cmdData)
    {
        switch (cmdData.Type)
        {
            case nameof(MoveCommand):
                float input = float.Parse(cmdData.Payload);
                return new MoveCommand(cmdData.Tick, input);
            case nameof(HealCommand):
                int healAmount = int.Parse(cmdData.Payload);
                return new HealCommand(cmdData.Tick, healAmount);
            case nameof(DamageCommand):
                int amount = int.Parse(cmdData.Payload);
                return new DamageCommand(cmdData.Tick, amount);
            default:
                return null;
        }
    }
}