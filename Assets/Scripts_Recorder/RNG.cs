public class UnityRng : IRng
{
    private System.Random _random;

    public int Seed { get; private set; }

    public UnityRng(int seed)
    {
        Seed = seed;
        _random = new System.Random(seed);
    }

    public float Range(float min, float max)
    {
        return (float)(_random.NextDouble() * (max - min) + min);
    }

    public int Range(int min, int max)
    {
        return _random.Next(min, max);
    }
}