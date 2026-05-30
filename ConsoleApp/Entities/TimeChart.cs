namespace ConsoleApp.Entities;

public class ProcessTimestamp
{
    public ProcessTimestamp(ProcessInfo processInfo, float startTime, float endTime)
    {
        this.ProcessInfo = processInfo;
        this.StartTime = startTime;
        this.EndTime = endTime;
    }

    public ProcessTimestamp(ProcessInfo processInfo, float startTime)
    {
        this.ProcessInfo = processInfo;
        this.StartTime = startTime;
        this.EndTime = 0f;
    }

    public ProcessInfo ProcessInfo { get; }
    public float StartTime { get; }
    public float EndTime { get; set; }
}