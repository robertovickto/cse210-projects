using System;

public class MathAssignment : Assignment

{

    // Attriutes

    private string _textBookSection;

    private string _problems;


    // Constructor

    public MathAssignment(string name, string topic, string textBookSection, string problems) : base(name, topic)

    {

        _textBookSection = textBookSection;

        _problems = problems;

    }


    // Method

    public string GetHomeworkList()

    {

        return $"Assignment to complete: {_textBookSection}, {_problems}";
        
    }
}