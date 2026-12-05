using System.IO; 

public class ChecklistGoal : Goal
{
    private int _amountCompleted = 0;
    private int _target;
    private int _bonus;

    public ChecklistGoal (string name, string description, int points, int target, int bonus) : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
    }

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public int GetTarget()
    {
        return _target;
    }

    public int GetBonus()
    {
        return _bonus;
    }

    public override void RecordEvent()
    {
        if (_amountCompleted < _target)
        {
            _amountCompleted++;
        }
    }

    public override bool IsComplete()
    {

        if (_amountCompleted == GetTarget())
        {
            return true;            
        }

        else
        {
            return false;
        }
    }

    public override string GetDetailsString()
    {
        bool complete = IsComplete();
        
        if(complete == true)
        {
            return $"[X] {GetName()} ({GetDescription()}) -- Currently completed: {_amountCompleted}/{GetTarget()}";     
        }

        else
        {
            return $"[ ] {GetName()} ({GetDescription()}) -- Currently completed: {_amountCompleted}/{GetTarget()}";
        }
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal|{GetName()}|{GetDescription()}|{GetPoints()}|{GetBonus()}|{GetTarget()}|{_amountCompleted}";
    }
}