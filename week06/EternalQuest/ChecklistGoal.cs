using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted = 0;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, string points, int target, int bonus) : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
    }

    public int GetAmountCompleted()
    {
        _amountCompleted += 1;
        return _amountCompleted;
    }

    public void SetAmountCompleted(int amount)
    {
        _amountCompleted = amount;
    }

    public int GetTarget()
    {
        return _target;
    }
    public void SetTarget(int target)
    {
        _target = target;
    }
    public int GetBonus()
    {
        return _bonus;
    }

    public void SetBonus(int bonus)
    {
        _bonus = bonus;
    }

    public override void RecordEvent()
    // marks a simple goal complete 
    // adds to the number of times a checklist goal has been completed. 
    // returns the point value (incl bonus) associated with recording the event 
    {
        if (GetAmountCompleted() > 0 && GetAmountCompleted() < _target)
        {
            Console.WriteLine($"   Congratulations! You have earned {GetPoints()} points.");
            _amountCompleted += 1;
        }

        else
        {
           int pointsPlusBonus = int.Parse(GetPoints()) + GetBonus();
            Console.WriteLine($"   Congratulations! You have earned {pointsPlusBonus} points!");
            _amountCompleted += 1;
        }

    }

    public override bool IsComplete()
    //return true if the goal is completed. 
    // The way you determine if a goal is complete is different for each type of goal.
    {
        if (GetAmountCompleted() == _target)
        {
            return true;

        }
        else
        {
            return false;
        }
    }

    public override string GetDetailsString() //details of a goal for a displayed list
    {
        if (_amountCompleted == 0)
        {
            return $"[ ] {GetName()} ({GetDescription()}) -- Currently completed: {_amountCompleted}/{_target}";
        }

        else if (GetAmountCompleted() > 0 && GetAmountCompleted() < _target)
        {
            _amountCompleted += 1;
            return $"[ ] {GetName()} ({GetDescription()}) -- Currently completed: {_amountCompleted}/{_target}";
        }

        else  
        {
            _amountCompleted += 1;
            return $"[x] {GetName()} ({GetDescription()}) -- Currently completed: {_amountCompleted}/{_target}";
        }

        
    }
    public override string GetStringRep() //provides all goal details to save to file and load later
    {
        return $"ChecklistGoal:{GetName()},{GetDescription()},{GetPoints()},{GetBonus()},{GetTarget()},{GetAmountCompleted()}";
    }
}