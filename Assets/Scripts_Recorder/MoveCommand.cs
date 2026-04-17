public class MoveCommand : ICommand
{
    public int Tick { get; private set; }
    public float VerticalInput { get; private set; }

    public MoveCommand(int tick, float input)
    {
        Tick = tick;
        VerticalInput = input;
    }

    public void Execute()
    {
        var player = UnityEngine.Object.FindObjectOfType<PlayerControllerRx>();
        if (player != null)
            player.ApplyInput(VerticalInput, UnityEngine.Time.fixedDeltaTime);
    }
}