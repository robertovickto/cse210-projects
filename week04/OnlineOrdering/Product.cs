using System;

public class Product

{

    //Attributes

    private string _name;

    private string _id;

    private decimal _price;

    private int _quantity;


    // Constructor

    public Product(string name, string id, decimal price, int quantity)

    {

        _name = name;

        _id = id;

        _price = price;

        _quantity = quantity;

    }

    // Methods

    public decimal TotalCost()

    {

        return _price * _quantity;

    }

    public string GetProductName()

    {

        return _name;

    }

    public string GetProductID()

    {

        return _id;
        
    }

}