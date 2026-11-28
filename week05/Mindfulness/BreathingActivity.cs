using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Breathing",
            "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        int remainingSeconds = GetDuration();
        bool breatheIn = true;

        while (remainingSeconds > 0)
        {
            Console.WriteLine();
            Console.WriteLine(breatheIn ? "Breathe in..." : "Breathe out...");

            int phaseSeconds = Math.Min(4, remainingSeconds);
            ShowCountDown(phaseSeconds);

            remainingSeconds -= phaseSeconds;
            breatheIn = !breatheIn;
        }

        DisplayEndingMessage();
    }
}