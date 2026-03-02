public class Product
{
    private string Name;
    private double Price;
    private int Quantity;

    public Product(string name , double price , int quantity)
    {
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public void PrintProduct()
    {
        System.Console.WriteLine($"{Name}: price {Price}: {Quantity} pcs");
    }
}