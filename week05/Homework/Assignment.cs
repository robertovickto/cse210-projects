using System;

public class Assignment

{

    //Attributes

    protected string _name;

    private string _topic;


    // Constructor

    public Assignment(string name, string topic)

    {

        _name = name;

        _topic = topic;

    }


    // Method

    public string GetSummary()

    {

        return $"Student: {_name}\nTopic: {_topic}";

    }

}