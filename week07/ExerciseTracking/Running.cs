using System;

public class Running : Activity
{
    private double _distance;

    public Running(string date, int min, double distance) : base(date, min)
    {
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }
    public override double GetSpeed()
    {
        double speed = ((_distance / GetMinutes()) * (double)60);
        return speed;
    }
    public override double GetPace()
    {
        double pace = GetMinutes()/ _distance;
        return pace;
    }

    public override string GetSummary()
    {
        string summary = ($"{GetDate()} Running ({GetMinutes()} min) - Distance {GetDistance()} km, Speed {GetSpeed()} km/h, Pace {GetPace()} min per km");
        return summary; ;
    }
}

