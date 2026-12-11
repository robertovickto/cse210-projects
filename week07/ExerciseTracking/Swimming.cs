using System;

public class Swimming : Activity

{

    // Attribute

    private int _laps;


    // Constructor

    public Swimming(DateTime date, int minutes, int laps) : base(date, minutes)

    {

        _laps = laps;

    }


    public override double GetDistance()

    {

        return _laps * 50 / 1000.0 * 0.62;

    }


    public override double GetSpeed()

    {

        return (GetDistance() / GetMinutes()) * 60;

    }
    

    public override double GetPace()

    {

        return GetMinutes() / GetDistance();
        
    }
}