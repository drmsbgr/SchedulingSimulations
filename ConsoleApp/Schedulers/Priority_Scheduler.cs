using ConsoleApp.Entities;

namespace ConsoleApp.Schedulers;

public class Priority_Scheduler(List<ProcessInfo> processes) : Scheduler(processes)
{
    public override string SchedulerName => "Priority Scheduler";

    public override List<ProcessTimestamp> Schedule()
    {
        return [];
    }
}
