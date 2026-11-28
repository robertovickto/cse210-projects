using System;
using System.IO.Compression;

class Program

{

    static void Main(string[] args)

    {

        Console.WriteLine("Hello World! This is the Homework Project.");

        Console.WriteLine();


        Assignment assignment = new Assignment("Roberto Vickto", "The Principle of Inheritance");

        Console.WriteLine(assignment.GetSummary());


        MathAssignment mathAssignment = new MathAssignment("Peace Dangana", "Fractions", "Section 8.2", "Problems 3-10");

        Console.WriteLine();

        Console.WriteLine(mathAssignment.GetSummary());

        Console.WriteLine(mathAssignment.GetHomeworkList());


        WritingAssignment writingAssignment = new WritingAssignment("Maryamu Robert", "The Human brain and mind", "Forgetfulness: A blessing or a curse");

        Console.WriteLine();

        Console.WriteLine(writingAssignment.GetSummary());

        Console.WriteLine(writingAssignment.GetWritingInfo());

    }

}