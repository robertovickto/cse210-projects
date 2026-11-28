using System;

public class WritingAssignment : Assignment

{

    //Attribute

    private string _title;


    // Constructor

    public WritingAssignment(string name, string topic, string title) : base(name, topic)

    {

        _title = title;

    }
    

    // Method

    public string GetWritingInfo()

    {

        return $"Essay: {_title} by {_name}";
        
    }

}