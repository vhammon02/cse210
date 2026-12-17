using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = new List<Activity>();

        Running running1 = new Running(3, new DateOnly(2022, 11, 1), 30);
        Running running2 = new Running(1.5, new DateOnly(2022, 11, 2), 14);
        Cycling cycling1 = new Cycling(15, new DateOnly(2022, 11, 3), 30);
        Cycling cycling2 = new Cycling(22, new DateOnly(2022, 11, 4), 45);
        Swimming swimming1 = new Swimming(40, new DateOnly(2022, 11, 5), 60);
        Swimming swimming2 = new Swimming(20, new DateOnly(2022, 11, 6), 30);

        activities.Add(running1);
        activities.Add(running2);
        activities.Add(cycling1);
        activities.Add(cycling2);
        activities.Add(swimming1);
        activities.Add(swimming2);

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}