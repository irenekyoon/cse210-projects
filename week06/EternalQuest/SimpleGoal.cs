using System;

public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, string points) : base(name, description, points)
    {

    }

    // public bool GetIsComplete()
    // {
    //     return false;
    // }

    // public void SetIsComplete(bool true)
    // {
    //     _isComplete = true;
    // }
    public override void RecordEvent()
    {
        Console.WriteLine($"   Congratulations! You have earned {GetPoints()} points.");
        IsComplete();

    }

    public override bool IsComplete()
    {
        Console.WriteLine($"[✔] {GetName()} ({GetDescription()})");
        _isComplete = true;
        return _isComplete;
    }

    public override string GetStringRep() //provides all goal details to save to file and load later
    {
        return $"SimpleGoal:{GetName()},{GetDescription()},{GetPoints()},False";
    }
}