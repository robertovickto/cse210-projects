using System;

public class Address

{

    // Attributes

    private string _street;

    private string _city;

    private string _state;

    private string _country;

    // Constructor

    public Address(string street, string city, string state, string country)

    {

        _street = street;

        _city = city;

        _state = state;

        _country = country;

    }

    // Methods

    public bool IsInUSA()

    {

        string country = _country.Trim().ToLower();

        return country == "us" || country == "usa" || country == "united states" || country == "united states of america";

    }

    public string GetFullAddress()

    {

       return $"{_street}\n{_city}, {_state}\n{_country}";

    }
    
}