using System;
using System.Threading;

public class Activity

{

    // Attributes

    private string _name;

    private string _description;

    private int _duration;


    // Constructor

    public Activity(string name, string description)

    {

        _name = name;

        _description = description;

    }



    // Methods

    public int GetDuration()

    {
        
        return _duration;

    }

    public void DisplayStartingMessage()

    {

        Console.WriteLine($"Hello!\nWelcome to the {_name} activity.");

        Console.WriteLine("");

        Console.WriteLine(_description);

        Console.WriteLine("");

        Console.Write("How long, in seconds, would you like your session to last? ");

        int seconds;

        while (!int.TryParse(Console.ReadLine(), out seconds) || seconds <= 0)

        {

            Console.WriteLine("Please enter a whole number greater than 0.");

        }

        _duration = seconds;

        Console.Clear();

        Console.WriteLine("Get ready...");

        Console.WriteLine("");

        ShowSpinner(5);

    }

    public void DisplayEndingMessage()

    {

        Console.WriteLine($"Well done!");

        Console.WriteLine("");

        ShowSpinner(5);

        Console.WriteLine($"You have completed {_duration} seconds of the {_name} activity.");

        Console.WriteLine("");

        ShowSpinner(5);

        Console.WriteLine("I hope you enjoyed the activity. Make sure to come back again.\nGoodbye!");

        Console.WriteLine("");

        ShowSpinner(5);

    }


    public void ShowSpinner(int seconds)

    {

        string[] animation = { ".", "o", "0", "O", "0", "o" };

        DateTime endTime = DateTime.Now.AddSeconds(seconds);

        int i = 0;

        while (DateTime.Now < endTime)

        {
            string dot = animation[i];

            Console.Write(dot);

            Thread.Sleep(250);

            Console.Write("\b \b");

            i++;

            if (i >= animation.Length)

            {

                i = 0;

            }

        }

    }

    public void ShowCountDown(int seconds)

    {
        
        for (int i = seconds; i > 0; i--)

        {

            Console.Write(i);

            Thread.Sleep(1000);

            Console.Write("\b \b");

        }
    }

}