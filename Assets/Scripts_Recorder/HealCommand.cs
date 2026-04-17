using UnityEngine;

public class HealCommand : ICommand
{
    public int Tick { get; private set; }
    public int HealAmount { get; private set; }

    public HealCommand(int tick, int healAmount)
    {
        Tick = tick;
        HealAmount = healAmount;
    }

    public void Execute()
    {
        var player = Object.FindObjectOfType<PlayerHealthRx>();
        if (player != null && player.CanHeal.CurrentValue)
        {
            player.CurrentHp.Value = Mathf.Min(player.CurrentHp.Value + HealAmount, 100);
            player.Medkits.Value--;
        }
    }
}