namespace ConsoleApp.Entities;

public class ProcessInfo(Process p, float arrivalTime) : Process(p.Name, p.BurstTime, p.Priority)
{
    public float ArrivalTime { get; set; } = arrivalTime;
}