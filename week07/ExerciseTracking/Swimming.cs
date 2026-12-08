public class Swimming : Activity
{
    private int _numOfLaps;

    public Swimming(string date, int minutes, int laps) : base(date, minutes)
    {
        _numOfLaps = laps;
    }

    public override double GetDistance()
    {
        return (_numOfLaps * 50.0) / 1000.0;
    }

    public override double GetPace()
    {
        return GetMinutes() / GetDistance();
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetMinutes()) * 60;
    }
}