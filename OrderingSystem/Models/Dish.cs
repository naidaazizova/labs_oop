namespace OrderingSystem.Models;

public class Dish(string name, decimal price)
{
    public string Name { get; } = name;
    public decimal Price { get; } = price;
}