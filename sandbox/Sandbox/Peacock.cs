using System;

public class Peacock : Bird
{
    // private string _season; // I don't need this as a field because a season isn't what a Sparrow is. 

    public Peacock(string name) : base(name)
    {

    }

    public override string GetSeasonActivity(string season) //season is only used here, so doesn't need to be a field
    {
        // _season = season;
        string activity = ($"During {season}, the {GetName()} conserve energy to stay warm");
        return activity;
    }

}