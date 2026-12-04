using System;
using System.Collections.Generic;
using System.IO;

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
                // Console.WriteLine("Create a New Goal");
                CreateGoal();

            }

            else if (userInt == 2)
            {

                ListGoalDetails();
            }

            else if (userInt == 3)
            {
                Console.WriteLine("Save Goals");
                //SaveGoals();
            }

            else if (userInt == 4)
            {
                Console.WriteLine("Load Goals");
                //LoadGoals();
            }

            else if (userInt == 5)
            {
                //Console.WriteLine("Record an Event");
                RecordEvent();
                //Console.WriteLine($"You now have {_score} points");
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
            // string name = "";
            // string description = "";
            // string points = "";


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
            // string name = "";
            // string description = "";
            // string points = "";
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
            // string name = "";
            // string description = "";
            // string points = "";
            // int target = 0;
            // int bonus = 0;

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
        // int listNumber = 1;
        // SimpleGoal simple = new SimpleGoal(_name, _description, _points);
        // Console.WriteLine(simple.GetDetailsString());
        
        // listNumber += 1;
        // EternalGoal eternal = new EternalGoal(_name, _description, _points);
        
        int listNumber = 1;
        foreach (Goal g in _goals)
        {
            Console.WriteLine($"{listNumber}. {g.GetDetailsString()} ");
            listNumber += 1;
        }

    }

    public void SaveGoals()
    {



    }

    public void LoadGoals()
    {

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
            //string pointsString = g.GetPoints();
            int points = int.Parse(g.GetPoints());
            _score += points;
        }
    }

}