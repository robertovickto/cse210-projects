using System;

public class Shape

{

    // Attribute

    private string _color;


    // Constructor

    public Shape(string color)

    {

        _color = color;

    }


    // Methods

    public void SetColor(string color)

    {

        _color = color;

    }

    public string GetColor()

    {

        return _color;

    }

    public virtual double GetArea()

    {

        return 0;

    }
    
}