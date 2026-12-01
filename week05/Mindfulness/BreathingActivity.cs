using System;
using System.Threading;

public class BreathingActivity : Activity

{

    // Constructor

    public BreathingActivity() : base("Breathing", "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.")

    {


    }


    // Method

    public void Run()

    {

        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)

        {

            Console.Write("Breathe in... ");

            Thread.Sleep(1000);

            ShowCountDown(5);

            Console.WriteLine("");
            Console.WriteLine("");

            Console.Write("Breathe out... ");

            Thread.Sleep(1000);

            ShowCountDown(5);

            Console.WriteLine("");
            Console.WriteLine("");

        }

        DisplayEndingMessage();

    }

}