using System;
using System.Drawing;

public class EternalGoal: Goal

{

    // Constructor

    public EternalGoal(string name, string description, int points) : base(name, description, points)

    {


    }

    // Methods

    public override int RecordEvent()

    {

        return _points;

    }

    public override bool IsComplete()

    {

        return false;

    }

    public override string GetStringRepresentation()

    {

        return $"EternalGOal : {_shortName} | {_description} | {_points}";

    }
    
}