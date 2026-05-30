using ConsoleApp.Entities;
using ConsoleApp.Schedulers;

var processList = new List<ProcessInfo>()
{
    new(new Process("P1", 10, 1), 0f),
    new(new Process("P2", 8, 3), 0f),
    new(new Process("P3", 7, 3), 2f),
    new(new Process("P4", 5, 2), 2f)
};

var scheduler1 = new FCFS_Scheduler(processList);
var scheduler2 = new SJF_PreemptiveScheduler(processList);
var scheduler3 = new SJF_Scheduler(processList);
var scheduler4 = new RoundRobin_Scheduler(processList);
var scheduler5 = new Priority_Scheduler(processList);

scheduler1.DisplayInput();
Console.WriteLine();

scheduler1.DisplayOutput();
scheduler2.DisplayOutput();
scheduler3.DisplayOutput();
scheduler4.DisplayOutput();
scheduler5.DisplayOutput();