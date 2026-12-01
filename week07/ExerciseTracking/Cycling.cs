using System;

public class Cycling : Activity
{
    private double _speed;

    public Cycling(string date, int min, double speed) : base(date, min)
    {
        _speed = speed;
    }

    public override double GetDistance()
    {
        double distance = GetSpeed() / (double)60 * GetMinutes();
        return distance;
    }
    public override double GetSpeed()
    {
        return _speed;
    }
    public override double GetPace()
    {
        double pace = (double)60 / _speed;
        return pace;
    }

    public override string GetSummary()
    {
        string summary = ($"{GetDate()} Stationary Bicycle ({GetMinutes()} min) - Distance {GetDistance()} km, Speed {GetSpeed()} km/h, Pace {GetPace()} min per km");
        return summary; 
    }
}

