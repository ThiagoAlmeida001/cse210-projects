using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running run1 = new Running("03 Nov 2022", 30, 4.8);
        Cycling cycling1 = new Cycling("03 Nov 2022", 30, 9.7);
        Swimming swimming1 = new Swimming("03 Nov 2022", 30, 9);

        activities.Add(run1);
        activities.Add(cycling1);
        activities.Add(swimming1);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}