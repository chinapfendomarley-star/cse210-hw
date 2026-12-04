using System.Text.Json.Serialization;

class QuestSaveData
{
    [JsonInclude]
    public int Version { get; private set; }

    [JsonInclude]
    public int Score { get; private set; }

    [JsonInclude]
    public List<Goal> Goals { get; private set; } = new();

    public QuestSaveData()
    {
    }

    public QuestSaveData(int version, int score, List<Goal> goals)
    {
        Version = version;
        Score = score;
        Goals = goals ?? throw new ArgumentNullException(nameof(goals));
    }
}
