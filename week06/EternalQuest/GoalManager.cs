using System;

using System.Collections.Generic;

public class GoalManager

{

    // Attributes

    private List<Goal> _goals;

    private int _score;

    private const int PointsPerLevel = 500;

    private string[] _rankTitles = { "Beginner", "Seeker", "Disciple", "Pilgrim", "Champion", "Ultimate" };


    public GoalManager()

    {

        _goals = new List<Goal>();

        _score = 0;

    }

    public void Start()

    {

        bool running = true;

        while (running)

        {

            Console.WriteLine();

            DisplayPlayerInfo();

            Console.WriteLine();

            Console.WriteLine("Menu Options:");

            Console.WriteLine("  1. Create New Goal");

            Console.WriteLine("  2. List Goals");

            Console.WriteLine("  3. Save Goals");

            Console.WriteLine("  4. Load Goals");

            Console.WriteLine("  5. Record Event");

            Console.WriteLine("  6. Quit");

            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            Console.WriteLine();

            switch (choice)

            {

                case "1":

                    CreateGoal();

                    break;

                case "2":

                    ListGoalDetails();

                    break;

                case "3":

                    SaveGoals();

                    break;

                case "4":

                    LoadGoals();

                    break;

                case "5":

                    RecordEvent();

                    break;

                case "6":

                    running = false;

                    Console.WriteLine("Keep going on your Eternal Quest. Goodbye!");

                    break;

                default:

                    Console.WriteLine("Please choose a number from 1 to 6.");

                    break;

            }

        }

    }

    public void DisplayPlayerInfo()

    {

        int level = GetLevel();

        int pointsIntoLevel = _score % PointsPerLevel;

        Console.WriteLine($"You have {_score} points.");

        Console.WriteLine($"Level {level}: {GetRankTitle(level)} ({pointsIntoLevel}/{PointsPerLevel} to next level)");

    }

    public void ListGoalNames()

    {

        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)

        {

            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");

        }

    }

    public void ListGoalDetails()

    {

        if (_goals.Count == 0)

        {

            Console.WriteLine("You don't have any goals yet.");

            return;

        }

        Console.WriteLine("The goals are:");

        for (int i = 0; i < _goals.Count; i++)

        {

            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");

        }

    }

    public void CreateGoal()

    {
        Console.WriteLine("The types of goals are:");

        Console.WriteLine("  1. Simple Goal");

        Console.WriteLine("  2. Eternal Goal");

        Console.WriteLine("  3. Checklist Goal");

        int type = ReadInt("Which type of goal would you like to create? ", 1, 3);

        Console.Write("What is the name of your goal? ");

        string name = Console.ReadLine();

        Console.Write("What is a short description of it? ");

        string description = Console.ReadLine();

        int points = ReadInt("What is the amount of points associated with this goal? ", 0, int.MaxValue);

        if (type == 1)

        {

            _goals.Add(new SimpleGoal(name, description, points));

        }

        else if (type == 2)

        {

            _goals.Add(new EternalGoal(name, description, points));

        }

        else

        {

            int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ", 1, int.MaxValue);

            int bonus = ReadInt("What is the bonus for accomplishing it that many times? ", 0, int.MaxValue);

            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));

        }

        Console.WriteLine("Goal created!");

    }


    public void RecordEvent()

    {

        if (_goals.Count == 0)

        {

            Console.WriteLine("You don't have any goals yet. Create one first.");
            return;

        }

        ListGoalNames();

        int choice = ReadInt("Which goal did you accomplish? ", 1, _goals.Count);
        Goal goal = _goals[choice - 1];

        int oldLevel = GetLevel();

        int pointsEarned = goal.RecordEvent();

        if (pointsEarned == 0 && goal.IsComplete())

        {

            Console.WriteLine("That goal is already complete, so no points were earned.");
            return;

        }

        _score += pointsEarned;

        Console.WriteLine($"Congratulations! You have earned {pointsEarned} points!");

        Console.WriteLine($"You now have {_score} points.");

        int newLevel = GetLevel();

        if (newLevel > oldLevel)

        {
            Console.WriteLine("");

            Console.WriteLine($"*** LEVEL UP! You are now Level {newLevel}: {GetRankTitle(newLevel)}! ***");

        }

    }

    public void SaveGoals()

    {

        Console.Write("What is the filename for the goal file? ");

        string filename = Console.ReadLine();

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);

            foreach (Goal goal in _goals)

            {

                writer.WriteLine(goal.GetStringRepresentation());

            }

        }

        Console.WriteLine("Goals saved.");

    }

    public void LoadGoals()

    {

        Console.Write("What is the filename for the goal file? ");

        string filename = Console.ReadLine();

        if (!File.Exists(filename))

        {

            Console.WriteLine("That file could not be found.");

            return;

        }

        try

        {

            string[] lines = File.ReadAllLines(filename);

            int loadedScore = int.Parse(lines[0]);

            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)

            {

                Goal goal = CreateGoalFromString(lines[i]);

                if (goal != null)

                {

                    loadedGoals.Add(goal);

                }

            }

            _score = loadedScore;

            _goals = loadedGoals;

            Console.WriteLine("Goals loaded.");

        }

        catch (Exception)

        {

            Console.WriteLine("That file could not be read. It may be damaged or in the wrong format.");

        }

    }

    // My own private methods

    private Goal CreateGoalFromString(string line)

    {

        if (string.IsNullOrWhiteSpace(line))

        {

            return null;

        }

        string[] split = line.Split(':', 2);

        string type = split[0];

        string[] parts = split[1].Split('|');

        if (type == "SimpleGoal")

        {

            return new SimpleGoal(parts[0], parts[1], int.Parse(parts[2]), bool.Parse(parts[3]));

        }

        else if (type == "EternalGoal")

        {

            return new EternalGoal(parts[0], parts[1], int.Parse(parts[2]));

        }

        else if (type == "ChecklistGoal")

        {

            return new ChecklistGoal(parts[0], parts[1], int.Parse(parts[2]), int.Parse(parts[3]), int.Parse(parts[4]), int.Parse(parts[5]));

        }

        return null;

    }

    private int ReadInt(string prompt, int min, int max)

    {

        int value;

        Console.Write(prompt);

        while (!int.TryParse(Console.ReadLine(), out value) || value < min || value > max)

        {

            Console.Write("Please enter a valid number: ");
            
        }

        return value;

    }

    private int GetLevel()

    {

        return (_score / PointsPerLevel) + 1;

    }

    private string GetRankTitle(int level)

    {

        int index = Math.Min(level - 1, _rankTitles.Length - 1);

        return _rankTitles[index];

    }

}