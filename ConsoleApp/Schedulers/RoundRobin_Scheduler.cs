using ConsoleApp.Entities;

namespace ConsoleApp.Schedulers;

public class RoundRobin_Scheduler(List<ProcessInfo> processes) : Scheduler(processes)
{
    public override string SchedulerName => "Round Robin Scheduler";

    public override List<ProcessTimestamp> Schedule()
    {
        return [];
    }
}
