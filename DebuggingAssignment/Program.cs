//***************************************************//
// Author: Antquan Smiley II
// Date: 12/2/2026
// Description: A shopping cart calculator that allows users to add purchased items
//***************************************************//
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Shopping Cart Calculator");
 
Console.Write("How many items are you purchasing? ");
int itemCount = int.Parse(Console.ReadLine());
 
decimal subtotal = 0m;
 
for (int i = 1; i <= itemCount; i++)
{
    Console.Write("Enter the price of item #{i}: "  );
    decimal price = decimal.Parse(Console.ReadLine());
 
    subtotal += price;
}
 
decimal discount = 0m;
 
if (subtotal >= 100m)
{
    discount = subtotal * 0.10m;
}
 
decimal Finaltotal = subtotal - discount;

Console.WriteLine("\n---- RECEIPT ----");
Console.WriteLine("Subtotal: $" + subtotal);
Console.WriteLine("Discount: $" + discount);
Console.WriteLine("Final Total: $" + Finaltotal);
 }
}
