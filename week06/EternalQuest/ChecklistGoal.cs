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
    public int GetTarget()
    {
        return _target;
    }

    public int GetBonus()
    {
        return _bonus;
    }
    public override void RecordEvent()
    {
        if (GetAmountCompleted() > 0 && GetAmountCompleted() < _target)
        {
            Console.WriteLine($"   Congratulations! You have earned {GetPoints()} points.");
        }

        else if (GetAmountCompleted() == _target)
        {
            Console.WriteLine($"   Congratulations! You have earned ({GetPoints()} + {_bonus}) points!");
        }

        else
        {
            Console.WriteLine("");
        }
    }

    public override bool IsComplete()
    {
        return true;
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

        else if (GetAmountCompleted() == _target)
        {
            _amountCompleted += 1;
            return $"[x] {GetName()} ({GetDescription()}) -- Currently completed: {_amountCompleted}/{_target}";

        }

        else
        {
            return "";
        }
    }
    public override string GetStringRep() //provides all goal details to save to file and load later
    {
        return $"ChecklistGoal:{GetName()},{GetDescription()},{GetPoints()},_bonus,_target,_amountCompleted";
    }
}