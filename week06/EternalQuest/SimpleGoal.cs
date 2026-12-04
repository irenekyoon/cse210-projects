using System;

public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, string points) : base(name, description, points)
    {

    }

    public override void RecordEvent()
    // marks a simple goal complete 
    // adds to the number of times a checklist goal has been completed. 
    // returns the point value (incl bonus) associated with recording the event 
    {
        //Console.WriteLine($"[x] {GetName()} ({GetDescription()})");
        Console.WriteLine($"Congratulations! You have earned {GetPoints()} points.");
        _isComplete = true;

    }

    public override bool IsComplete()
    // return true if the goal is completed. 
    // The way you determine if a goal is complete is different for each type of goal.
    {
        if (_isComplete == true)
        {
            return _isComplete;
        }
        else
        {
            return false;
        }
    }
    public override string GetDetailsString()
    {
        if (_isComplete == false)
        {
            return base.GetDetailsString();
        }
        else
        {
            return $"[x] {GetName()} ({GetDescription()})";
        }
    }
    public override string GetStringRep() //provides all goal details to save to file and load later
    {
        return $"SimpleGoal:{GetName()},{GetDescription()},{GetPoints()},False";
    }
}