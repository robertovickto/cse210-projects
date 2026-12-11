using System;

public abstract class Activity

{

    // Attributes

    private DateTime _date;

    private int _minutes;


    // Constructor

    public Activity(DateTime date, int minutes)

    {

        _date = date;

        _minutes = minutes;

    }


    // Methods

    public int GetMinutes()

    {

        return _minutes;

    }


    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public string GetSummary()

    {

        string dateText = _date.ToString("dd MMM yyyy");

        string activityName = GetType().Name;

        return $"{dateText} {activityName} ({_minutes} min): Distance {GetDistance():F1} miles, Speed: {GetSpeed():F1} mph, Pace: {GetPace():F2} min per mile";

    }

}