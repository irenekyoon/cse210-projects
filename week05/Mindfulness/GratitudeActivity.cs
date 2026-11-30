using System;

public class GratitudeActivity : Activity
{
    private int _count = 0;
    public GratitudeActivity(string name, string description) : base(name, description)
    {

    }

    public void GuideGratitude()
    {
        DisplayIntroMessage();
        Console.WriteLine();

        Console.WriteLine("Consider these words from President Thomas S. Monson:");
        Console.WriteLine("Gratitude is a divine principle. Sincerely giving thanks not only helps us recognize our blessings, but it also unlocks the doors of heaven and helps us feel God’s love.");
        Console.WriteLine("When you are finished reading, press Enter.");
        Console.ReadLine();
        Console.WriteLine("List the people, events and things that you are truly grateful for:");
        Console.WriteLine();
        Console.Write("You may begin in: ");
        DisplayCountdown();
        GetUserList();

        Console.WriteLine();
        DisplayEndMessage();
    }

    public void GetUserList()
    {
        DateTime timeStart = DateTime.Now;
        DateTime timeStop = timeStart.AddSeconds(GetDuration());
        while (DateTime.Now < timeStop)
        {
            Console.Write("> ");
            Console.ReadLine();
            _count += 1;
        }
        Console.WriteLine($"You have practiced gratitude {_count} times!");
    }


}