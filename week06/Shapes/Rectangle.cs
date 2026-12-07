using System;

public class Rectangle : Shape
{

    // Attributes

    private double _length = 0;

    private double _width = 0;


    // Constructor

    public Rectangle(string color, double length, double width) : base(color)

    {

        _length = length;

        _width = width;

    }


    // Method

    public override double GetArea()

    {

        return _length * _width;

    }
    
}