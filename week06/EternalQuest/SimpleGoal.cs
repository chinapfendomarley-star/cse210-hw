using System.Text.Json.Serialization;

class SimpleGoal : Goal
{
    [JsonInclude]
    public bool Completed { get; private set; }

    [JsonIgnore]
    public override bool IsComplete => Completed;

    [JsonIgnore]
    public override string Status => Completed ? "[X]" : "[ ]";

    public SimpleGoal()
    {
    }

    public SimpleGoal(string name, int points) : base(name, points)
    {
    }

    public override int RecordEvent()
    {
        if (Completed)
        {
            return 0;
        }

        Completed = true;
        return Points;
    }
}
