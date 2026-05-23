namespace VendingMachine.Program;

using VendingMachine.Inventory;

public class VendorMachine
{
    public static void Main()
    {
        Console.WriteLine("==============================");
        Console.WriteLine("Welcome to the Vendor Machine!");

        Inventory.DisplayAvailableItems();

        Console.Write("Enter the code of the item you want to purchase: ");
        var code = Console.ReadLine() ?? string.Empty;
        Console.Write("Proceed with the payment: ");

        if (!decimal.TryParse(Console.ReadLine(), out var amount))
        {
            Console.WriteLine("Invalid payment amount entered.");
            return;
        }

        var item = Inventory.FindByCode(code.ToUpper());

        if (item is null)
        {
            Console.WriteLine("Invalid code selected.");
            return;
        }

        var isValidPrice = amount >= item.Price;
        var change = amount - item.Price;

        Console.WriteLine(! isValidPrice 
            ? "Insufficient price for the item selected." 
            : $"Congratulations on purchasing the item: {item.Name}. Your change is: {change:c}");
    }
}