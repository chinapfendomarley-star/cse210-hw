using System.Text.Json;

class Program
{
    private const string DefaultSaveFile = "eternalquest.json";
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    static void Main(string[] args)
    {
        Quest quest = new();
        AddScriptureStudyGoals(quest);
        bool running = true;

        Console.WriteLine("=================================");
        Console.WriteLine(" ETERNAL QUEST: SCRIPTURE STUDY");
        Console.WriteLine("=================================");
        Console.WriteLine("Build a daily habit of studying the scriptures.");

        //Loop showing the menu until the user quits or closes the input stream.
        while (running)
        {
            DisplayScore(quest);
            Console.WriteLine("\n1. List goals");
            Console.WriteLine("2. Create a goal");
            Console.WriteLine("3. Record a goal event");
            Console.WriteLine("4. Save progress");
            Console.WriteLine("5. Load progress");
            Console.WriteLine("6. Quit");
            Console.Write("\nChoose Option: ");

            string choice = Console.ReadLine();
            if (choice == null)
            {
                break;
            }

            try
            {
                switch (choice)
                {
                    case "1":
                        ListGoals(quest);
                        break;
                    case "2":
                        CreateGoal(quest);
                        break;
                    case "3":
                        RecordEvent(quest);
                        break;
                    case "4":
                        SaveProgress(quest);
                        break;
                    case "5":
                        quest = LoadProgress(quest);
                        break;
                    case "6":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Please choose an option from 1 to 6.");
                        break;
                }
            }
            catch (EndOfStreamException)
            {
                running = false;
            }
        }

        Console.WriteLine("Goodbye!");
    }

    private static void DisplayScore(Quest quest)
    {
        Console.WriteLine($"\nScore: {quest.Score} points | Level {quest.Level} - {quest.LevelTitle}");
        Console.WriteLine($"Next level in {quest.PointsToNextLevel} points.");
    }

    private static void AddScriptureStudyGoals(Quest quest)
    {
        // Themed examples supplemented by level progression, progress goals, and point penalties.
        quest.AddGoal(new EternalGoal("Read or study the scriptures", 25));
        quest.AddGoal(new ChecklistGoal("Study the scriptures 7 days", 20, 7, 100));
        quest.AddGoal(new ProgressGoal("Memorize 5 verses", 15, 5, 75));
        quest.AddGoal(new SimpleGoal("Finish this week's Come, Follow Me study", 150));
    }

    private static void ListGoals(Quest quest)
    {
        if (quest.Goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }

        Console.WriteLine("\nYour goals:");
        foreach (Goal goal in quest.Goals)
        {
            Console.WriteLine($"{goal.Status} {goal.Name}");
        }
    }

    private static void CreateGoal(Quest quest)
    {
        Console.WriteLine("\nScripture-study goal type:");
        Console.WriteLine("1. Simple - finish one study task");
        Console.WriteLine("2. Eternal - repeat a daily scripture habit");
        Console.WriteLine("3. Checklist - study for a set number of days");
        Console.WriteLine("4. Progress - work toward several verses or chapters");
        Console.WriteLine("5. Distraction habit - lose points when it interrupts study");
        int type = ReadInt("Choose a type: ", 1, 5);
        string name = ReadText("Goal name: ");

        //subtype receives only the values its own completion rule needs.
        Goal goal;
        switch (type)
        {
            case 1:
                goal = new SimpleGoal(name, ReadPositiveInt("Points for completion: "));
                break;
            case 2:
                goal = new EternalGoal(name, ReadPositiveInt("Points per event: "));
                break;
            case 3:
                goal = new ChecklistGoal(
                    name,
                    ReadPositiveInt("Points per event: "),
                    ReadPositiveInt("Number of times to complete: "),
                    ReadPositiveInt("Completion bonus: "));
                break;
            case 4:
                goal = new ProgressGoal(
                    name,
                    ReadPositiveInt("Points per event: "),
                    ReadPositiveInt("Progress events needed: "),
                    ReadPositiveInt("Completion bonus: "));
                break;
            default:
                goal = new NegativeGoal(name, ReadPositiveInt("Points lost per event: "));
                break;
        }

        quest.AddGoal(goal);
        Console.WriteLine($"Created goal: {goal.Name}");
    }

    private static void RecordEvent(Quest quest)
    {
        if (quest.Goals.Count == 0)
        {
            Console.WriteLine("Create a goal before recording an event.");
            return;
        }

        Console.WriteLine("\nChoose a goal to record:");
        for (int i = 0; i < quest.Goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {quest.Goals[i].Name} {quest.Goals[i].Status}");
        }

        int index = ReadInt("Goal number: ", 1, quest.Goals.Count) - 1;
        if (quest.Goals[index].IsComplete)
        {
            Console.WriteLine("That goal is already complete.");
            return;
        }

        //selected goal determines its progress and point reward.
        int points = quest.RecordEvent(index);
        if (points >= 0)
        {
            Console.WriteLine($"Recorded! You earned {points} points.");
        }
        else
        {
            Console.WriteLine($"Recorded. You lost {-points} points.");
        }
    }

    private static void SaveProgress(Quest quest)
    {
        string path = ReadOptionalPath();
        try
        {
            // serializing the score and polymorphic goal list, including each goal's saved progress.
            string json = JsonSerializer.Serialize(quest.ToSaveData(), JsonOptions);
            File.WriteAllText(path, json);
            Console.WriteLine($"Progress saved to {path}.");
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                   ex is ArgumentException || ex is NotSupportedException)
        {
            Console.WriteLine($"Could not save progress: {ex.Message}");
        }
    }

    private static Quest LoadProgress(Quest currentQuest)
    {
        string path = ReadOptionalPath();
        try
        {
            // Replacing the current quest only after the loaded data passes validation.
            string json = File.ReadAllText(path);
            QuestSaveData data = JsonSerializer.Deserialize<QuestSaveData>(json, JsonOptions);
            Quest loadedQuest = Quest.FromSaveData(data);
            Console.WriteLine($"Progress loaded from {path}.");
            return loadedQuest;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                   ex is ArgumentException || ex is NotSupportedException ||
                                   ex is JsonException || ex is InvalidDataException)
        {
            Console.WriteLine($"Could not load progress: {ex.Message}");
            return currentQuest;
        }
    }

    private static string ReadOptionalPath()
    {
        Console.Write($"File name (press Enter for {DefaultSaveFile}): ");
        string path = Console.ReadLine();
        if (path == null)
        {
            throw new EndOfStreamException();
        }

        return string.IsNullOrWhiteSpace(path) ? DefaultSaveFile : path.Trim();
    }

    private static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine();
            if (value == null)
            {
                throw new EndOfStreamException();
            }

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            Console.WriteLine("Please enter a value.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        return ReadInt(prompt, 1, int.MaxValue);
    }

    private static int ReadInt(string prompt, int minimum, int maximum)
    {
        // loop asking users for input is a whole number within the requested bounds.
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (input == null)
            {
                throw new EndOfStreamException();
            }

            if (int.TryParse(input, out int value) && value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.WriteLine($"Enter a whole number from {minimum} to {maximum}.");
        }
    }
}
