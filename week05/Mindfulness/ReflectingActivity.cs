using System;
using System.Collections.Generic;

public class ReflectingActivity : Activity

{

    // Attributes

    private Dictionary<string, List<string>> _promptsAndQuestions;

    private string _currentPrompt;

    private Random _random = new Random();


    // Constructor

    public ReflectingActivity() : base("Reflecting", "This activity will help you reflect on times in your life when you have shown strength and resilience. This will help you recognize the power you have and how you can use it in other aspects of your life.")

    {

        _promptsAndQuestions = new Dictionary<string, List<string>>

        {

            ["Think of a time when you stood up for someone else."] = new List<string>

            {

                "What gave you the courage to speak up?",
                "How did the other person react?",
                "Would you do the same thing again?",
                "What did this experience teach you about yourself?",
                "Was there anything you would have done differently?",
                "How did this experience change your perspective on standing up for others?"

            },

            ["Think of a time when you did something really difficult."] = new List<string>

            {

                "What made this so hard?",
                "How did you get started?",
                "What did you learn about yourself through this experience?",
                "What kept you going when things became challenging?",
                "Who or what helped you overcome the difficulty?",
                "How has this experience influenced the way you approach challenges today?"

            },

            ["Think of a time when you helped someone in need."] = new List<string>

            {

                "How did you notice they needed help?",
                "How did you feel when it was complete?",
                "How can you keep this experience in mind in the future?",
                "What motivated you to offer your help?",
                "What impact do you think your actions had on that person?",
                "What did this experience teach you about kindness and compassion?"

            },

            ["Think of a time when you did something truly selfless."] = new List<string>

            {
                "Why was this experience meaningful to you?",
                "What is your favorite thing about this experience?",
                "Have you ever done anything like this before?",
                "What did you have to sacrifice or give up to help someone else?",
                "How did this experience affect your relationship with the person?",
                "What did you discover about the value of putting others first?"
            },

            ["Think of a time when you overcame a fear or stepped outside your comfort zone."] = new List<string>

            {

                "What were you afraid of?",
                "What motivated you to face this fear?",
                "How did you feel before and after the experience?",
                "What did you discover about your abilities?",
                "What would you say to someone facing a similar fear?",
                "How has this experience influenced your willingness to try new things?"

            }

        };

    }


    // Methods

    public string GetRandomPrompt()

    {

        List<string> prompts = new List<string>(_promptsAndQuestions.Keys);

        _currentPrompt = prompts[_random.Next(prompts.Count)];

        return _currentPrompt;

    }


    public string GetRandomQuestion()

    {

        List<string> questions = _promptsAndQuestions[_currentPrompt];

        return questions[_random.Next(questions.Count)];

    }

    public void DisplayQuestions()

    {

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)

        {

            Console.WriteLine($">>> {GetRandomQuestion()} <<<");

            Console.WriteLine("");

            ShowSpinner(5);

        }

    }
    
    public void Run()

    {

        DisplayStartingMessage();

        Console.WriteLine("Consider the following prompt:");

        Console.WriteLine("");

        Console.WriteLine($">>> {GetRandomPrompt()} <<<");

        Console.WriteLine("");

        Console.Write("When you have something in mind, press enter to continue.");

        Console.ReadLine();

        Console.WriteLine("");

        Console.WriteLine("Now ponder on each of the following questions as they relate to this experience.");

        Console.WriteLine("");

        Console.Write("You may begin in: ");

        ShowCountDown(5);

        Console.Clear();

        DisplayQuestions();

        DisplayEndingMessage();

    }

}