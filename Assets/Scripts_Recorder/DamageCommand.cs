public class DamageCommand : ICommand
{
    public int Tick { get; private set; }
    public int Amount { get; private set; }

    public DamageCommand(int tick, int amount)
    {
        Tick = tick;
        Amount = amount;
    }

    public void Execute()
    {
        var player = UnityEngine.Object.FindObjectOfType<PlayerHealthRx>();
        if (player != null)
            player.TakeDamage(Amount);
    }
}