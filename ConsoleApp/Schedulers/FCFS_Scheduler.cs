using ConsoleApp.Entities;

namespace ConsoleApp.Schedulers;

public class FCFS_Scheduler(List<ProcessInfo> processes) : Scheduler(processes)
{
    public override string SchedulerName => "First Came First Serve Scheduler";

    public override List<ProcessTimestamp> Schedule()
    {
        var output = new List<ProcessTimestamp>();
        var startTime = 0f;
        var currentTime = 0f;

        while (_processes.Any(x => !x.IsCompleted))
        {
            var currentProcess = _processes.First(x => !x.IsCompleted && x.ArrivalTime <= currentTime);

            if (currentProcess.ExecutionTime == currentProcess.BurstTime)
            {
                currentProcess.Complete();
                output.Add(new ProcessTimestamp(currentProcess, startTime, currentTime));
                startTime = currentTime;
            }
            else
            {
                currentProcess.Execute();
                currentTime += 1f;
            }
        }

        return output;
    }
}
