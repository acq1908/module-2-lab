
using System;

public class OrderService
{
    private void ProcessOrder(string action, string productName, int quantity, double price)
    {
        double totalPrice = quantity * price;
        Console.WriteLine($"Order for {productName} {action}. Total: {totalPrice}");
    }

    public void CreateOrder(string productName, int quantity, double price)
    {
        ProcessOrder("created", productName, quantity, price);
    }

    public void UpdateOrder(string productName, int quantity, double price)
    {
        ProcessOrder("updated", productName, quantity, price);
    }
}

public abstract class Vehicle
{
    public abstract string Type { get; }
    public void Start()
    {
        Console.WriteLine($"{Type} is starting");
    }

    public void Stop()
    {
        Console.WriteLine($"{Type} is stopping");
    }
}

public class Car : Vehicle
{
    public override string Type => "Car";
}

public class Truck : Vehicle
{
    public override string Type => "Truck";
}

public class Calculator
{
    public int Add(int a, int b)
    {
        return a + b;
    }
}

public class SimpleService
{
    public void DoSomething()
    {
        Console.WriteLine("Doing something...");
    }
}

public class Circle
{
    private double _radius;

    public Circle(double radius)
    {
        _radius = radius;
    }

    public double CalculateArea()
    {
        return Math.PI * _radius * _radius;
    }
}

public class Square
{
    private double _side;

    public Square(double side)
    {
        _side = side;
    }

    public double CalculateArea()
    {
        return _side * _side;
    }
}

public class MathOperations
{
    public int Add(int a, int b)
    {
        return a + b;
    }
}

