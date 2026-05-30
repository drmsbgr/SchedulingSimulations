using ConsoleApp.Entities;

namespace ConsoleApp.Schedulers;

public abstract class Scheduler
{
    public abstract string SchedulerName { get; }
    protected readonly List<ProcessInfo> _processes = [];

    public Scheduler(List<ProcessInfo> processes)
    {
        foreach (var item in processes)
            _processes.Add(new ProcessInfo(item, item.ArrivalTime));
    }

    public virtual void AddProcess(Process p, float arrivalTime)
    {
        _processes.Add(new ProcessInfo(p, arrivalTime));
    }

    public abstract List<ProcessTimestamp> Schedule();

    public virtual void DisplayInput()
    {
        _processes
        .ForEach(x => Console.WriteLine($"{x.Name} - {x.ArrivalTime}, {x.BurstTime}, {x.Priority}"));
    }

    public void DisplayOutput()
    {
        Console.WriteLine(SchedulerName);
        var output = Schedule();
        output.ForEach(x => Console.WriteLine($"{x.ProcessInfo.Name} => {x.StartTime}ms-{x.EndTime}ms"));
        Console.WriteLine();
    }
}