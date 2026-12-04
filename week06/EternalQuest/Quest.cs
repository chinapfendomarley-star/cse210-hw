class Quest
{
    private readonly List<Goal> _goals = new();
    private int _score;

    public IReadOnlyList<Goal> Goals => _goals;
    public int Score => _score;
    public int Level => Math.Max(1, _score / 1000 + 1);
    public string LevelTitle => Level switch
    {
        1 => "Scripture Seeker",
        2 => "Diligent Reader",
        3 => "Scripture Scholar",
        _ => "Faithful Disciple"
    };
    public int PointsToNextLevel => 1000 - Math.Max(0, _score) % 1000;

    public void AddGoal(Goal goal)
    {
        ArgumentNullException.ThrowIfNull(goal);
        _goals.Add(goal);
    }

    public int RecordEvent(int index)
    {
        if (index < 0 || index >= _goals.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        int points = _goals[index].RecordEvent();
        _score += points;
        return points;
    }

    public QuestSaveData ToSaveData()
    {
        return new QuestSaveData(1, _score, _goals.ToList());
    }

    public static Quest FromSaveData(QuestSaveData data)
    {
        if (data == null || data.Version != 1 || data.Goals == null)
        {
            throw new InvalidDataException("The save file is missing required data or uses an unsupported version.");
        }

        Quest quest = new() { _score = data.Score };
        foreach (Goal goal in data.Goals)
        {
            if (goal == null)
            {
                throw new InvalidDataException("The save file contains an empty goal.");
            }

            goal.Validate();
            quest._goals.Add(goal);
        }

        return quest;
    }
}
