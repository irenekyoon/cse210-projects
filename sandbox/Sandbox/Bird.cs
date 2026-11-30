using System;

public abstract class Bird
{
    private string _name;

    public Bird(string name)
    {
        _name = name;
    }

    public string GetName()
    {
        return _name;
    }

    public void SetName(string name)
    {
        _name = name;
    }

    public abstract string GetSeasonActivity(string season);
}