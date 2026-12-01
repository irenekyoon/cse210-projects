using System;

public abstract class Activity
{
    private string _date;
    private int _min; // length of activity in minutes


    public Activity(string date, int min)
    {
        _date = date;
        _min = min;
    }
    public string GetDate()
    {
        return _date;
    }
    public int GetMinutes()
    {
        return _min;
    }
    public void SetMinutes(int min)
    {
        _min = min;
    }
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();

    public virtual string GetSummary()
    {
        return "";
    }
}