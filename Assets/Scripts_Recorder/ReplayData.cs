using System.Collections.Generic;

[System.Serializable]
public class ReplayData
{
    public int Seed;
    public int TickRate;
    public List<CommandData> Commands;

    [System.Serializable]
    public class CommandData
    {
        public int Tick;
        public string Type;
        public string Payload;
    }
}