using System;

class Program

{

    static void Main(string[] args)

    {

        // I did a bit of gamification and added levels the user can attain after 500 points. Different levels come with different ranks.

        // I wrote code to make sure I validate all user inputs and handle incorrect or invalid inputs.

        // Wrote code to handle damaged or missing files.

        GoalManager manager = new GoalManager();
        manager.Start();

    }

}