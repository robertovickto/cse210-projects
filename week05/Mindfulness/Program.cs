using System;
using System.Threading;

class Program
{
    static void Main(string[] args)

    {

        // 1. In the reflection activity, I made each reflection prompt have its own set of related questions, instead of drawing from one general list of questions.

        // 2. I wrote code to ensure that all user input is validated and invalid entries are handled, so that typing something other than what is required does not crash the program.

        bool running = true;

        while (running)

        {

            Console.Clear();

            Console.WriteLine("Mindfulness Program");

            Console.WriteLine("");

            Console.WriteLine("Menu Options:");

            Console.WriteLine("  1. Start breathing activity");

            Console.WriteLine("  2. Start reflecting activity");

            Console.WriteLine("  3. Start listing activity");

            Console.WriteLine("  4. Quit");

            Console.WriteLine("");
            
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();

            Console.Clear();

            if (choice == "1")

            {

                BreathingActivity breathing = new BreathingActivity();

                breathing.Run();

            }

            else if (choice == "2")

            {

                ReflectingActivity reflecting = new ReflectingActivity();

                reflecting.Run();

            }

            else if (choice == "3")

            {

                ListingActivity listing = new ListingActivity();

                listing.Run();

            }

            else if (choice == "4")

            {

                running = false;

                Console.WriteLine("Goodbye!");

            }

            else

            {

                Console.WriteLine("Please choose 1, 2, 3, or 4.");

                Thread.Sleep(3000);

            }

        }
        
    }

}