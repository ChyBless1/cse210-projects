using System;
using System.Collections.Generic;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"Your current score is: {_score}");
        DisplayAchievementBadges();
    }

    public void ListGoalNames()
{
    if (_goals.Count == 0)
    {
        Console.WriteLine("No goals have been created yet.");
        return;
    }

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
        Console.WriteLine("No goals have been created yet.");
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
    Console.WriteLine("Choose a goal type:");
    Console.WriteLine("1. Simple goal");
    Console.WriteLine("2. Eternal goal");
    Console.WriteLine("3. Checklist goal");

    int choice = ReadInt("Enter your choice: ");

    if (choice < 1 || choice > 3)
    {
        Console.WriteLine("Please choose 1, 2, or 3.");
        return;
    }

    Console.Write("Enter the goal name: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Enter a description: ");
    string description = Console.ReadLine() ?? "";

    int points = ReadInt("How many points is this goal worth? ");

    if (choice == 1)
    {
        _goals.Add(new SimpleGoal(name, description, points));
    }
    else if (choice == 2)
    {
        _goals.Add(new EternalGoal(name, description, points));
    }
    else
    {
        int target = ReadInt("How many times must you complete it? ");

        while (target <= 0)
        {
            Console.WriteLine("The target must be at least 1.");
            target = ReadInt("Enter the target number: ");
        }

        int bonus = ReadInt("How many bonus points for reaching the target? ");

        _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
    }

    Console.WriteLine("Goal created successfully.");
}

private int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);

        if (int.TryParse(Console.ReadLine(), out int number))
        {
            return number;
        }

        Console.WriteLine("Please enter a whole number.");
    }
}

public void RecordEvent()
{
    if (_goals.Count == 0)
    {
        Console.WriteLine("There are no goals to record yet.");
        return;
    }

    ListGoalNames();
    int goalNumber = ReadInt("Which goal did you accomplish? ");

    if (goalNumber < 1 || goalNumber > _goals.Count)
    {
        Console.WriteLine("That is not a valid goal number.");
        return;
    }

    Goal selectedGoal = _goals[goalNumber - 1];

    if (selectedGoal.IsComplete())
    {
        Console.WriteLine("That goal is already complete.");
        return;
    }

    selectedGoal.RecordEvent();
    _score += selectedGoal.GetPoints();

    if (selectedGoal is ChecklistGoal checklistGoal && checklistGoal.IsComplete())
    {
        _score += checklistGoal.GetBonus();
        Console.WriteLine($"Congratulations! You earned a {checklistGoal.GetBonus()} point bonus.");
    }

    Console.WriteLine($"You earned {selectedGoal.GetPoints()} points.");
}

public void Start()
{
    bool running = true;

    while (running)
    {
        Console.WriteLine();
        Console.WriteLine("Eternal Quest Menu");
        Console.WriteLine("1. Show score");
        Console.WriteLine("2. List goal names");
        Console.WriteLine("3. List goal details");
        Console.WriteLine("4. Create a goal");
        Console.WriteLine("5. Record a goal event");
        Console.WriteLine("6. Save goals");
        Console.WriteLine("7. Load goals");
        Console.WriteLine("8. Quit");

        int choice = ReadInt("Choose an option: ");

        switch (choice)
        {
            case 1:
                DisplayPlayerInfo();
                break;
            case 2:
                ListGoalNames();
                break;
            case 3:
                ListGoalDetails();
                break;
            case 4:
                CreateGoal();
                break;
            case 5:
                RecordEvent();
                break;
            case 6:
                SaveGoals();
                break;
            case 7:
                LoadGoals();
                break;
            case 8:
                running = false;
                Console.WriteLine("Goodbye!");
                break;
            default:
                Console.WriteLine("Please choose a number from 1 to 8.");
                break;
        }
    }
}

public void SaveGoals()
{
    List<string> lines = new List<string>();

    // Save the score on the first line.
    lines.Add(_score.ToString());

    // Save each goal on its own line.
    foreach (Goal goal in _goals)
    {
        lines.Add(goal.GetStringRepresentation());
    }

    try
    {
        System.IO.File.WriteAllLines("goals.txt", lines);
        Console.WriteLine("Your goals and score have been saved.");
    }
    catch (Exception error)
    {
        Console.WriteLine($"Could not save the file: {error.Message}");
    }
}

public void LoadGoals()
{
    string filename = "goals.txt";

    if (!System.IO.File.Exists(filename))
    {
        Console.WriteLine("No saved goals file was found.");
        return;
    }

    try
    {
        string[] lines = System.IO.File.ReadAllLines(filename);

        if (lines.Length == 0)
        {
            Console.WriteLine("The saved file is empty.");
            return;
        }

        _goals.Clear();

        if (int.TryParse(lines[0], out int savedScore))
        {
            _score = savedScore;
        }
        else
        {
            _score = 0;
        }

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(',');

            if (parts[0] == "SimpleGoal" && parts.Length >= 5)
            {
                SimpleGoal goal = new SimpleGoal(
                    parts[1], parts[2], int.Parse(parts[3]));

                if (bool.Parse(parts[4]))
                {
                    goal.RecordEvent();
                }

                _goals.Add(goal);
            }
            else if (parts[0] == "EternalGoal" && parts.Length >= 4)
            {
                _goals.Add(new EternalGoal(
                    parts[1], parts[2], int.Parse(parts[3])));
            }
            else if (parts[0] == "ChecklistGoal" && parts.Length >= 7)
            {
                ChecklistGoal goal = new ChecklistGoal(
                    parts[1],
                    parts[2],
                    int.Parse(parts[3]),
                    int.Parse(parts[5]),
                    int.Parse(parts[6]));

                int amountCompleted = int.Parse(parts[4]);

                for (int count = 0; count < amountCompleted; count++)
                {
                    goal.RecordEvent();
                }

                _goals.Add(goal);
            }
        }

        Console.WriteLine("Your goals and score have been loaded.");
    }
    catch (Exception error)
    {
        Console.WriteLine($"Could not load the file: {error.Message}");
    }
}

private void DisplayAchievementBadges()
{
    Console.WriteLine("Achievement badges:");
    bool earnedAny = false;

    if (_goals.Count >= 1)
    {
        Console.WriteLine("- Goal Setter: created your first goal");
        earnedAny = true;
    }

    if (_score >= 100)
    {
        Console.WriteLine("- Century Club: earned 100 points");
        earnedAny = true;
    }

    if (_goals.Count >= 3)
    {
        Console.WriteLine("- Quest Collector: created three goals");
        earnedAny = true;
    }

    if (!earnedAny)
    {
        Console.WriteLine("- No badges yet. Keep questing!");
    }
}
}