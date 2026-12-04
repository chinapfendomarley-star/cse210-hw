class EternalGoal : Goal
{
    public EternalGoal()
    {
    }

    public EternalGoal(string name, int points) : base(name, points)
    {
    }

    public override bool IsComplete => false;

    public override string Status => "[ ]";

    public override int RecordEvent()
    {
        return Points;
    }
}
