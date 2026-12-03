using System;

public class ChecklistGoal : Goal
{
    private int __amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, string points, int target, int bonus) : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
    }

    public override void RecordEvent()
    {

    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString() //details of a goal for a displayed list
    {
        return "";
    }
    public override string GetStringRep() //provides all goal details to save to file and load later
    {
        return "";
    }
}