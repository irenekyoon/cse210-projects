using System;

public abstract class Goal
{
    private string _shortName;
    private string _description;
    private string _points;

    public Goal(string name, string description, string points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public virtual void RecordEvent()
    {

    }

    public virtual bool IsComplete()
    {
        return false;
    }

    public virtual string GetDetailsString() //details of a goal for a displayed list
    {
        return "";
    }

    public virtual string GetStringRep() //provides all goal details to save to file and load later
    {
        return "";
    }
}
