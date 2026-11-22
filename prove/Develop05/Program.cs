Console.OutputEncoding = System.Text.Encoding.UTF8;

// Extra creativity: total points determine the user's level and title.
const string saveFile = "eternal-quest.txt";
List<Goal> goals = [];
int score = 0;
bool hasUnsavedChanges = false;

while (true)
{
    ShowStatus();
    Console.WriteLine("\nWhat would you like to do?");
    Console.WriteLine("1. Create goal");
    Console.WriteLine("2. List goals");
    Console.WriteLine("3. Save");
    Console.WriteLine("4. Load");
    Console.WriteLine("5. Record event");
    Console.WriteLine("6. Quit");
    Console.Write("Please enter your choice: ");
    string choice = Console.ReadLine() ?? "";

    switch (choice)
    {
        case "1": CreateGoal(); break;
        case "2": ListGoals(); break;
        case "3": SaveProgress(); break;
        case "4": LoadProgress(); break;
        case "5": RecordGoal(); break;
        case "6": if (QuitProgram()) return; break;
        default: Console.WriteLine("Please choose a number from 1 to 6."); break;
    }
}

void ShowStatus()
{
    int level = score / 500 + 1;
    string title = level switch
    {
        1 => "Beginner",
        2 => "Intermediate",
        3 => "Advanced",
        _ => "Expert"
    };
    Console.WriteLine($"\nScore: {score} points | Level {level}: {title}");
}

void ListGoals()
{
    Console.WriteLine();
    if (goals.Count == 0) { Console.WriteLine("No goals yet."); return; }

    for (int i = 0; i < goals.Count; i++)
    {
        Goal goal = goals[i];
        Console.WriteLine($"{i + 1}. {goal.GetName()} {goal.GetStatus()} — {goal.GetDescription()} ({goal.GetPoints()} points)");
    }
}

void CreateGoal()
{
    Console.WriteLine("Choose a goal type: 1. Simple  2. Eternal  3. Checklist");
    Console.Write("Please enter your choice: ");
    string type = Console.ReadLine() ?? "";
    if (type is not "1" and not "2" and not "3")
    {
        Console.WriteLine("That goal type is not available.");
        return;
    }

    string name = ReadText("Enter the goal name: ");
    string description = ReadText("Enter a short description: ");
    int points = ReadNumber("Enter points earned each time: ");

    Goal goal;
    if (type == "1")
    {
        goal = new SimpleGoal(name, description, points);
    }
    else if (type == "2")
    {
        goal = new EternalGoal(name, description, points);
    }
    else
    {
        int targetCount = ReadPositiveNumber("Enter how many times to complete it: ");
        int bonusPoints = ReadNumber("Enter the completion bonus: ");
        goal = new ChecklistGoal(name, description, points, targetCount, bonusPoints);
    }

    goals.Add(goal);
    hasUnsavedChanges = true;
    Console.WriteLine("Goal created.");
}

void RecordGoal()
{
    ListGoals();
    if (goals.Count == 0) return;

    int number = ReadPositiveNumber("Enter the number of the goal you completed: ");
    if (number > goals.Count)
    {
        Console.WriteLine("That goal number is not on the list.");
        return;
    }

    Goal goal = goals[number - 1];
    bool wasComplete = goal.IsComplete;
    int earned = goal.RecordEvent();
    score += earned;
    if (!wasComplete || earned > 0) hasUnsavedChanges = true;

    if (wasComplete)
        Console.WriteLine("That goal is already complete.");
    else
        Console.WriteLine($"You earned {earned} points.");
}

void SaveProgress()
{
    List<string> lines = [];
    lines.Add(score.ToString());
    lines.Add(goals.Count.ToString());

    foreach (Goal goal in goals)
    {
        if (goal is SimpleGoal simpleGoal)
        {
            lines.Add("Simple");
            lines.Add(simpleGoal.GetName());
            lines.Add(simpleGoal.GetDescription());
            lines.Add(simpleGoal.GetPoints().ToString());
            lines.Add(simpleGoal.Completed.ToString());
        }
        else if (goal is EternalGoal eternalGoal)
        {
            lines.Add("Eternal");
            lines.Add(eternalGoal.GetName());
            lines.Add(eternalGoal.GetDescription());
            lines.Add(eternalGoal.GetPoints().ToString());
            lines.Add(eternalGoal.TimesCompleted.ToString());
        }
        else if (goal is ChecklistGoal checklistGoal)
        {
            lines.Add("Checklist");
            lines.Add(checklistGoal.GetName());
            lines.Add(checklistGoal.GetDescription());
            lines.Add(checklistGoal.GetPoints().ToString());
            lines.Add(checklistGoal.TargetCount.ToString());
            lines.Add(checklistGoal.BonusPoints.ToString());
            lines.Add(checklistGoal.TimesCompleted.ToString());
        }
    }

    File.WriteAllLines(saveFile, lines);
    hasUnsavedChanges = false;
    Console.WriteLine("Progress saved to a text file.");
}

void LoadProgress()
{
    if (!File.Exists(saveFile))
    {
        Console.WriteLine("No text save file found.");
        return;
    }

    if (hasUnsavedChanges)
    {
        Console.Write("Loading will replace your unsaved progress. Continue? (y/n): ");
        if (!string.Equals(Console.ReadLine(), "y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Load canceled.");
            return;
        }
    }

    try
    {
        string[] lines = File.ReadAllLines(saveFile);
        int lineNumber = 0;
        int loadedScore = ReadNonNegativeNumber();
        int goalCount = ReadNonNegativeNumber();
        List<Goal> loadedGoals = [];

        for (int i = 0; i < goalCount; i++)
        {
            string type = ReadNextLine();
            string name = ReadNextLine();
            string description = ReadNextLine();
            int points = ReadNonNegativeNumber();

            if (type == "Simple")
            {
                bool completed = bool.Parse(ReadNextLine());
                loadedGoals.Add(new SimpleGoal(name, description, points, completed));
            }
            else if (type == "Eternal")
            {
                int timesCompleted = ReadNonNegativeNumber();
                loadedGoals.Add(new EternalGoal(name, description, points, timesCompleted));
            }
            else if (type == "Checklist")
            {
                int targetCount = ReadPositiveNumberFromFile();
                int bonusPoints = ReadNonNegativeNumber();
                int timesCompleted = ReadNonNegativeNumber();
                loadedGoals.Add(new ChecklistGoal(name, description, points,
                    targetCount, bonusPoints, timesCompleted));
            }
            else
            {
                throw new FormatException();
            }
        }

        if (lineNumber != lines.Length) throw new FormatException();

        score = loadedScore;
        goals = loadedGoals;
        hasUnsavedChanges = false;
        Console.WriteLine("Progress loaded from the text file.");

        string ReadNextLine()
        {
            if (lineNumber >= lines.Length) throw new FormatException();
            return lines[lineNumber++];
        }

        int ReadNonNegativeNumber()
        {
            int number = int.Parse(ReadNextLine());
            if (number < 0) throw new FormatException();
            return number;
        }

        int ReadPositiveNumberFromFile()
        {
            int number = ReadNonNegativeNumber();
            if (number == 0) throw new FormatException();
            return number;
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("The text save file is incomplete or has invalid information. Your current progress was kept.");
    }
    catch (OverflowException)
    {
        Console.WriteLine("A number in the save file is too large. Your current progress was kept.");
    }
    catch (IOException)
    {
        Console.WriteLine("The text save file could not be read. Your current progress was kept.");
    }
}

bool QuitProgram()
{
    if (!hasUnsavedChanges) return true;

    Console.Write("You have unsaved progress. Save and quit, discard and quit, or cancel? ");
    string choice = (Console.ReadLine() ?? "").Trim();
    if (choice.Equals("save", StringComparison.OrdinalIgnoreCase))
    {
        SaveProgress();
        return true;
    }
    if (choice.Equals("discard", StringComparison.OrdinalIgnoreCase)) return true;

    Console.WriteLine("Quit canceled.");
    return false;
}

string ReadText(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine() ?? "";
}

int ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int number) && number >= 0) return number;
        Console.WriteLine("Enter a whole number that is zero or greater.");
    }
}

int ReadPositiveNumber(string prompt)
{
    while (true)
    {
        int number = ReadNumber(prompt);
        if (number > 0) return number;
        Console.WriteLine("Enter a number greater than zero.");
    }
}
