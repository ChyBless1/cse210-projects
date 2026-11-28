using System;

public class SensesActivity : Activity
{
    public SensesActivity()
        : base(
            "Senses",
            "This activity will guide you to notice the world around you using your senses."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("Notice each sense quietly. You do not need to type anything.");

        string[] sensePrompts =
        {
            "Notice 5 things you can see.",
            "Notice 4 things you can feel.",
            "Notice 3 things you can hear.",
            "Notice 2 things you can smell.",
            "Notice 1 thing you can taste."
        };

        int duration = GetDuration();
        int stagesToShow = Math.Min(duration, sensePrompts.Length);
        int secondsPerStage = duration / stagesToShow;
        int extraSeconds = duration % stagesToShow;

        for (int i = 0; i < stagesToShow; i++)
        {
            Console.WriteLine();
            Console.WriteLine(sensePrompts[i]);

            int stageSeconds = secondsPerStage;

            if (i < extraSeconds)
            {
                stageSeconds++;
            }

            ShowCountDown(stageSeconds);
        }

        DisplayEndingMessage();
    }
}