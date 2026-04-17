public interface ICommand
{
    int Tick { get; }
    void Execute();
}