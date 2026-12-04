class NegativeGoal : Goal
{
    public NegativeGoal()
    {
    }

    public NegativeGoal(string name, int pointsLost) : base(name, pointsLost)
    {
    }

    public override bool IsComplete => false;

    public override string Status => "[ ]";

    public override int RecordEvent()
    {
        return -Points;
    }
}
