using System;

public class EternalGoal : Goal
{


    public EternalGoal(string name, string description, string points) : base(name, description, points)
    {

    }

    public override void RecordEvent()
    {
        Console.WriteLine($"   Congratulations! You have earned {GetPoints()} points.");
        // Console.WriteLine($"[ ] {GetName()} ({GetDescription()})");
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetStringRep() //provides all goal details to save to file and load later
    {
        return $"EternalGoal:{GetName()},{GetDescription()},{GetPoints()}";
    }
}