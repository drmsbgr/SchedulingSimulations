using ConsoleApp.Entities;

namespace ConsoleApp.Schedulers;

/// <summary>
/// preemptive
/// </summary>
public class SJF_PreemptiveScheduler(List<ProcessInfo> processes) : Scheduler(processes)
{
    public override string SchedulerName => "Short Job First Scheduler (Preemptive)";

    public override List<ProcessTimestamp> Schedule()
    {
        var output = new List<ProcessTimestamp>();

        float currentTime = 0f;
        ProcessInfo? lastProcessInfo = null;
        ProcessTimestamp? lastOutput = null;

        while (_processes.Any(x => !x.IsCompleted))
        {
            var currentProcessInfo = _processes
                .Where(x => !x.IsCompleted && x.ArrivalTime <= currentTime)
                .OrderBy(x => x.RemainingTime)
                .First();

            if (currentProcessInfo != lastProcessInfo)
            {
                //işlem değişti

                lastOutput?.EndTime = currentTime;
                lastOutput = new ProcessTimestamp(currentProcessInfo, currentTime, 0f);
                output.Add(lastOutput);
            }

            lastProcessInfo = currentProcessInfo;

            if (currentProcessInfo.ExecutionTime == currentProcessInfo.BurstTime)
            {
                currentProcessInfo.Complete();
                lastOutput?.EndTime = currentTime;
            }
            else
            {
                currentProcessInfo.Execute();
                currentTime += 1f;
            }
        }

        return output;
    }
}