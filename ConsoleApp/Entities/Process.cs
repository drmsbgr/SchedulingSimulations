namespace ConsoleApp.Entities;

public class Process(string name, float burstTime, int priority)
{
    public string Name { get; } = name;
    public float BurstTime { get; } = burstTime;
    public float ExecutionTime { get; private set; } = 0f;
    public float RemainingTime => BurstTime - ExecutionTime;
    public int Priority { get; } = priority;
    public bool IsCompleted { get; private set; } = false;

    public void Execute() => ExecutionTime += 1f;
    public void Complete() => IsCompleted = true;
}
