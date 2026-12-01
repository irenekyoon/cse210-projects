using System;

public class Swimming : Activity
{
    private int _laps;

    public Swimming(string date, int min, int laps) : base(date, min)
    {
        _laps = laps;
    }

    public int GetLaps()
    {
        return _laps;
    }
    public void SetLaps(int laps)
    {
        _laps = laps;
    }
    public override double GetDistance()
    {
        double distance = GetLaps() * (double)50 / (double)1000;
        return distance;
    }
    public override double GetSpeed()
    {
        double speed = (GetDistance() / GetMinutes()) * (double)60;
        return speed;
    }
    public override double GetPace()
    {
        double pace = (double)60 / GetSpeed();
        return pace;
    }

    public override string GetSummary()
    {
        string summary = ($"{GetDate()} Swimming ({GetMinutes()} min) - Distance {GetDistance()} km, Speed {GetSpeed()} km/h, Pace {GetPace()} min per km, Number of laps {GetLaps()}");
        return summary;
    }
}

