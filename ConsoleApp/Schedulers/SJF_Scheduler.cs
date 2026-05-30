using ConsoleApp.Entities;

namespace ConsoleApp.Schedulers;

/// <summary>
/// non preemptive
/// </summary>
public class SJF_Scheduler(List<ProcessInfo> processes) : Scheduler(processes)
{
    public override string SchedulerName => "Short Job First Scheduler (Non-Preemptive)";
    public override List<ProcessTimestamp> Schedule()
    {
        var output = new List<ProcessTimestamp>();

        float currentTime = 0f;

        while (_processes.Any(x => !x.IsCompleted))
        {
            var currentProcessInfo = _processes
                .Where(x => !x.IsCompleted && x.ArrivalTime <= currentTime)
                .OrderBy(x => x.BurstTime)
                .First();

            var startTime = currentTime;

            while (!currentProcessInfo.IsCompleted)
            {
                if (currentProcessInfo.ExecutionTime == currentProcessInfo.BurstTime)
                {
                    currentProcessInfo.Complete();
                    output.Add(new ProcessTimestamp(currentProcessInfo, startTime, currentTime));
                }
                else
                {
                    currentProcessInfo.Execute();
                    currentTime += 1f;
                }
            }
        }

        return output;
    }
}
