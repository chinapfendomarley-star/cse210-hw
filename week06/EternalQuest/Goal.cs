using System.Text.Json.Serialization;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "goalType")]
[JsonDerivedType(typeof(SimpleGoal), "simple")]
[JsonDerivedType(typeof(EternalGoal), "eternal")]
[JsonDerivedType(typeof(ChecklistGoal), "checklist")]
[JsonDerivedType(typeof(ProgressGoal), "progress")]
[JsonDerivedType(typeof(NegativeGoal), "negative")]
abstract class Goal
{
    [JsonInclude]
    public string Name { get; private set; } = "";

    [JsonInclude]
    public int Points { get; private set; }

    [JsonIgnore]
    public abstract bool IsComplete { get; }

    [JsonIgnore]
    public abstract string Status { get; }

    protected Goal()
    {
    }

    protected Goal(string name, int points)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("A goal name is required.", nameof(name));
        }

        if (points <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(points), "Points must be greater than zero.");
        }

        Name = name.Trim();
        Points = points;
    }

    public abstract int RecordEvent();

    public virtual void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name) || Points <= 0)
        {
            throw new InvalidDataException("A saved goal has invalid name or point values.");
        }
    }
}
