using System.Text.Json.Serialization;

class ChecklistGoal : Goal
{
    [JsonInclude]
    public int TargetCount { get; private set; }

    [JsonInclude]
    public int Bonus { get; private set; }

    [JsonInclude]
    public int CompletedCount { get; private set; }

    [JsonIgnore]
    public override bool IsComplete => CompletedCount >= TargetCount;

    [JsonIgnore]
    public override string Status => $"{(IsComplete ? "[X]" : "[ ]")} Completed {CompletedCount}/{TargetCount} times";

    public ChecklistGoal()
    {
    }

    public ChecklistGoal(string name, int points, int targetCount, int bonus) : base(name, points)
    {
        if (targetCount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(targetCount), "The target must be greater than zero.");
        }

        if (bonus <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(bonus), "The bonus must be greater than zero.");
        }

        TargetCount = targetCount;
        Bonus = bonus;
    }

    public override int RecordEvent()
    {
        if (IsComplete)
        {
            return 0;
        }

        CompletedCount++;
        return Points + (IsComplete ? Bonus : 0);
    }

    public override void Validate()
    {
        base.Validate();
        if (TargetCount <= 0 || Bonus <= 0 || CompletedCount < 0 || CompletedCount > TargetCount)
        {
            throw new InvalidDataException("A saved checklist goal has invalid progress or bonus values.");
        }
    }
}
