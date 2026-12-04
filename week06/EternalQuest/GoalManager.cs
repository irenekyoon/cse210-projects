using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    private string _name = "";
    private string _description = "";
    private string _points = "";
    private int _target = 0;
    private int _bonus = 0;

    public GoalManager()
    {

    }

    public void Start() //starts menu loop. serves as "main" for GoalManager class
    {
        List<Goal> _goals = new List<Goal>();
        SimpleGoal simple = new SimpleGoal(_name, _description, _points);
        int userInt = 0;
        while (userInt != 6)
        {
            DisplayPointsInfo();

            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Please select a choice from the menu: ");
            string userChoice = Console.ReadLine();
            userInt = int.Parse(userChoice);

            if (userInt == 1)
            {
                CreateGoal();
                Console.WriteLine();
            }

            else if (userInt == 2)
            {
                ListGoalDetails();
                Console.WriteLine();
            }

            else if (userInt == 3)
            {
                Console.Write("What is the filename for the goal file? ");
                string file = Console.ReadLine();
                SaveGoals(file);
            }

            else if (userInt == 4)
            {
                Console.Write("What is the filename for the goal file? ");
                string file = Console.ReadLine();
                LoadGoals(file);
            }

            else if (userInt == 5)
            {
                RecordEvent();
                Console.WriteLine();
            }

            else
            {
                break;
            }
        }
    }

    public void DisplayPointsInfo() //displays current points just before menu display
    {
        Console.WriteLine($"You have {_score} points.");
    }

    public void CreateGoal()
    {
        Console.WriteLine();
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");
        string userChoice = Console.ReadLine();
        if (userChoice == "1")
        {
            Console.Write("What is the name of your goal? ");
            _name = Console.ReadLine();
            Console.Write("What is a short description of it? ");
            _description = Console.ReadLine();
            Console.Write("What is the amount of points associated with this goal? ");
            _points = Console.ReadLine();
            SimpleGoal simple = new SimpleGoal(_name, _description, _points);
            _goals.Add(simple);
            simple.SetName(_name);
            simple.SetDescription(_description);
            simple.SetPoints(_points);

        }
        else if (userChoice == "2")
        {
            Console.Write("What is the name of your goal? ");
            _name = Console.ReadLine();
            Console.Write("What is a short description of it? ");
            _description = Console.ReadLine();
            Console.Write("What is the amount of points associated with this goal? ");
            _points = Console.ReadLine();
            EternalGoal eternal = new EternalGoal(_name, _description, _points);
            _goals.Add(eternal);
        }

        else if (userChoice == "3")
        {
            Console.Write("What is the name of your goal? ");
            _name = Console.ReadLine();
            Console.Write("What is a short description of it? ");
            _description = Console.ReadLine();
            Console.Write("What is the amount of points associated with this goal? ");
            _points = Console.ReadLine();
            Console.Write("How many times does this goal need to be accomplished for a bonus? ");
            _target = int.Parse(Console.ReadLine());
            Console.Write("What is the bonus for accomplishing it that many times? ");
            _bonus = int.Parse(Console.ReadLine());
            ChecklistGoal checklist = new ChecklistGoal(_name, _description, _points, _target, _bonus);
            _goals.Add(checklist);
        }
    }

    // public void ListGoalNames() //lists the names of each of the goals
    // {
    //     SimpleGoal sim = new SimpleGoal(sim.GetName(), sim.GetDescription(), sim.GetPoints());
    //     Console.WriteLine(sim.GetName());
    // }

    public void ListGoalDetails() //lists details, including ✖ to mark complete
    {
        int listNumber = 1;
        foreach (Goal g in _goals)
        {
            Console.WriteLine($"{listNumber}. {g.GetDetailsString()} ");
            listNumber += 1;
        }
    }

    public void SaveGoals(string file)
    {
        string filename = file;

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            foreach (Goal g in _goals)
            {
                outputFile.WriteLine(g.GetStringRep());
            }
        }
    }

    public void LoadGoals(string file)
    {
        List<Goal> _goals = new List<Goal>();

        string[] lines = System.IO.File.ReadAllLines(file);
        foreach (string line in lines)
        {
            string[] parts = line.Split(":");
            string goalClass = parts[0];
            string attributes = parts[1];
            if (goalClass == "SimpleGoal")
            {
                String[] parts2 = attributes.Split(",");
                string name = parts2[0];
                string description = parts2[1];
                string points = parts2[2];
                SimpleGoal simple = new SimpleGoal(name, description, points);
                _goals.Add(simple);
                simple.SetName(name);
                simple.SetDescription(description);
                simple.SetPoints(points);
            }
            else if (goalClass == "EternalGoal")
            {
                String[] parts2 = attributes.Split(",");
                string name = parts2[0];
                string description = parts2[1];
                string points = parts2[2];
                EternalGoal eternal = new EternalGoal(name, description, points);
                _goals.Add(eternal);
                eternal.SetName(name);
                eternal.SetDescription(description);
                eternal.SetPoints(points);
            }
            else if (goalClass == "CheckListGoal")
            {
                String[] parts2 = attributes.Split(",");
                string name = parts2[0];
                string description = parts2[1];
                string points = parts2[2];
                string bonus = parts2[3];
                string target = parts2[4];
                string amountCompleted = parts2[5];
                ChecklistGoal checklist = new ChecklistGoal(_name, _description, _points, _target, _bonus);
                _goals.Add(checklist);
                checklist.SetName(name);
                checklist.SetDescription(description);
                checklist.SetPoints(points);
                checklist.SetTarget(int.Parse(target));
                checklist.SetBonus(int.Parse(bonus));
                checklist.SetAmountCompleted(int.Parse(amountCompleted));
            }
        }
    }

    public void RecordEvent()
    {
        Console.WriteLine("The goals are:");
        ListGoalDetails();

        Console.WriteLine("Which goal did you accomplish? ");
        string userEvent = Console.ReadLine();
        if (userEvent == "1")

        {
            _goals[0].RecordEvent();

        }
        foreach (Goal g in _goals)
        {
            int points = int.Parse(g.GetPoints());
            _score += points;
        }
    }

}