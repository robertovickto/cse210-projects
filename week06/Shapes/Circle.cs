using System;

public class Circle : Shape

{

    // Attributes

    private double _radius = 0;


    // Constructor

    public Circle(string color, double radius) : base(color)

    {

        _radius = radius;

    }


    // Method

    public override double GetArea()
    {

        return Math.PI * (_radius * _radius);

    }

}