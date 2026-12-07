using System;
using System.ComponentModel.DataAnnotations;

public class Square : Shape

{

    // Attributes

    private double _length = 0;


    // Constructor

    public Square(string color, double length) : base(color)

    {

        _length = length;

    }


    // Method

    public override double GetArea()

    {

        return _length * _length;

    }

}