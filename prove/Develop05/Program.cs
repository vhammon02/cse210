using System.Text.Json;
Console.OutputEncoding = System.Text.Encoding.UTF8;

// Extra creativity: total points determine the user's level and practical title.
const string saveFile = "eternal-quest.json";
var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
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
        1 => "Begginer",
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
        Console.WriteLine($"{i + 1}. {goal.Name} {goal.GetStatus()} — {goal.Description} ({goal.Points} points)");
    }
}

void CreateGoal()
{
    Console.Write("Goal type (1 simple, 2 eternal, 3 checklist): ");
    string type = Console.ReadLine() ?? "";
    if (type is not "1" and not "2" and not "3")
    {
        Console.WriteLine("Unknown goal type; nothing was added.");
        return;
    }

    string name = ReadText("Name: ");
    string description = ReadText("Description: ");
    int points = ReadNumber("Points per completion: ");

    Goal goal = type switch
    {
        "1" => new SimpleGoal(name, description, points),
        "2" => new EternalGoal(name, description, points),
        _ => new ChecklistGoal(name, description, points,
            ReadPositiveNumber("How many times to complete it? "), ReadNumber("Completion bonus: "))
    };

    goals.Add(goal);
    hasUnsavedChanges = true;
    Console.WriteLine("Goal created.");
}

void RecordGoal()
{
    ListGoals();
    if (goals.Count == 0) return;
    int number = ReadPositiveNumber("Which goal number did you complete? ");
    if (number > goals.Count) { Console.WriteLine("That goal number is not on the list."); return; }

    Goal goal = goals[number - 1];
    bool wasComplete = goal.IsComplete;
    int earned = goal.RecordEvent();
    score += earned;
    if (!wasComplete || earned > 0) hasUnsavedChanges = true;
    Console.WriteLine(earned == 0 ? "That goal is already complete." : $"You earned {earned} points.");
}

void SaveProgress()
{
    string json = JsonSerializer.Serialize(new { Score = score, Goals = goals }, jsonOptions);
    File.WriteAllText(saveFile, json);
    hasUnsavedChanges = false;
    Console.WriteLine("Progress saved.");
}

void LoadProgress()
{
    if (!File.Exists(saveFile)) { Console.WriteLine("No save file found."); return; }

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
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(saveFile));
        JsonElement root = document.RootElement;
        int loadedScore = root.GetProperty("Score").GetInt32();
        List<Goal>? loadedGoals = JsonSerializer.Deserialize<List<Goal>>(
            root.GetProperty("Goals").GetRawText(), jsonOptions);
        if (loadedGoals is null)
        {
            Console.WriteLine("The save file does not contain a valid goal list.");
            return;
        }

        score = loadedScore;
        goals = loadedGoals;
        hasUnsavedChanges = false;
        Console.WriteLine("Progress loaded.");
    }
    catch (JsonException)
    {
        Console.WriteLine("The save file is damaged or contains invalid data. Your current progress was kept.");
    }
    catch (KeyNotFoundException)
    {
        Console.WriteLine("The save file is missing a required field. Your current progress was kept.");
    }
    catch (InvalidOperationException)
    {
        Console.WriteLine("The save file has an unexpected format. Your current progress was kept.");
    }
}

bool QuitProgram()
{
    if (!hasUnsavedChanges) return true;

    Console.Write("You have unsaved progress. (S)ave and quit, (D)iscard and quit, or (C)ancel? ");
    string choice = (Console.ReadLine() ?? "").Trim();
    if (choice.Equals("S", StringComparison.OrdinalIgnoreCase))
    {
        SaveProgress();
        return true;
    }
    if (choice.Equals("D", StringComparison.OrdinalIgnoreCase)) return true;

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
