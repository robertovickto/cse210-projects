using System;
using System.Threading;

public class ListingActivity : Activity

{

    // Attributes

    private int _count;

    private List<string> _prompts;


    // Constructor

    public ListingActivity() : base("Listing", "This activity will help you reflect on the good things in your life by having you list as many things as you can think of that are a blessing to you.")

    {

        _count = 0;

        _prompts = new List<string>

        {

            "Who are the people in your life that you appreciate?",
            "What are personal strengths of yours?",
            "Who are people that you have helped this week?",
            "When have you felt the Holy Ghost this month?",
            "Who are some of your personal heroes?"

        };

    }


    // Methods

    public string GetRandomPrompt()

    {

        Random random = new Random();

        int index = random.Next(_prompts.Count);

        return _prompts[index];

    }

    public List<string> GetListFromUser()

    {

        List<string> userList = new List<string>();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)

        {

            Console.Write(">>> ");

            string listItem = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(listItem))

            {

                userList.Add(listItem);

            }

        }

        return userList;

    }
    

    public void Run()

    {

        DisplayStartingMessage();

        Console.WriteLine("List as many responses as you can to the following prompt:");

        Console.WriteLine("");

        Console.WriteLine($">>> {GetRandomPrompt()} <<<");

        Console.WriteLine("");

        Console.Write("You may begin in... ");

        ShowCountDown(5);

        Console.WriteLine("");
        Console.WriteLine("");

        List<string> userList = GetListFromUser();

        _count = userList.Count;

        Console.WriteLine("");

        Console.WriteLine($"You listed {_count} things! Isn't that beautiful?");

        Thread.Sleep(2000);

        Console.WriteLine("");

        DisplayEndingMessage();

    }

}