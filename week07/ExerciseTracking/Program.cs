using System;

class Program
{
    static void Main(string[] args)
    {
        Running run = new Running("30 Nov 2026", 30, 10);
        Cycling cycle = new Cycling("01 Dec 2026", 45, 30);
        Swimming swim = new Swimming("02 Dec 2026", 30, 10);

        List<Activity> activities = new List<Activity>();
        activities.Add(run);
        activities.Add(cycle);
        activities.Add(swim);

        foreach (Activity a in activities)
        {
            Console.WriteLine(a.GetSummary());
        }
    }
}