using System;

public class Customer

{

    //Attributes

    private string _name;

    private Address _address;

    // Constructor

    public Customer(string name, Address address)

    {

        _name = name;

        _address = address;

    }

    // Methods

    public bool LivesInUSA()

    {

        return _address.IsInUSA();

    }

    public string GetName()

    {

        return _name;

    }

    public string GetAddressText()

    {

        return _address.GetFullAddress();
        
    }

}