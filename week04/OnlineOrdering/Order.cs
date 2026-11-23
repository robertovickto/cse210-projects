using System;
using System.Collections.Generic;

public class Order

{

    //Atributes

    private Customer _customer;

    private List<Product> _products;

    // Constructor

    public Order(Customer customer)

    {

        _customer = customer;

        _products = new List<Product>();

    }

    // Methods

    public void AddProduct(Product product)

    {

        _products.Add(product);

    }

    public decimal TotalOrderCost()

    {

        decimal totalOrderCost = 0;

        foreach (Product product in _products)

        {

            totalOrderCost += product.TotalCost();

        }

        return totalOrderCost;

    }

    public decimal TotalPrice()

    {

        decimal shippingPrice = 0;

        if (_customer.LivesInUSA())

        {

            shippingPrice = 5;

        }

        else

        {

            shippingPrice = 35;

        }

        return TotalOrderCost() + shippingPrice;

    }

    public string ShippingLabel()

    {

        return $"{_customer.GetName()}\n{_customer.GetAddressText()}";

    }
    
    public string PackingLabel()

    {

        string packingLabel = "";

        foreach (Product product in _products)

        {

            packingLabel += $"Name: {product.GetProductName()} - ID: {product.GetProductID()}\n";

        }

        return packingLabel;

    }
}