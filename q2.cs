class Program2
{
    static void Main2()
    {
        int price = 25;
        int quantity = 4;
 
        int subtotal = price * quantity;
 
        int discount = 10;
 
        int finalTotal = subtotal - discount;
 
        Console.WriteLine("Price: " + price);
        Console.WriteLine("Quantity: " + quantity);
        Console.WriteLine("Subtotal: " + subtotal);
        Console.WriteLine("Discount: " + discount);
        Console.WriteLine("Final Total: " + finalTotal);
    }
}