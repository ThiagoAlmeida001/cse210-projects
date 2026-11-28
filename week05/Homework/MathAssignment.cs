

public class MathAssignment : Assignment
{
    private string _textbookSection;
    private string _problems;

    public MathAssignment(string studentName, string topic, string testbookSection, string problems) : base(studentName, topic)
    {
        _textbookSection = testbookSection;
        _problems = problems;
    }

    public string GetTextbookSection()
    {
        return _textbookSection;
    }

    public string GetProblems()
    {
        return _problems;
    }
    public string GetHomeworkList()
    {
        return _textbookSection + " " + _problems;
    }
}