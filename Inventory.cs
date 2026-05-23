namespace VendingMachine.Inventory;

using VendingMachine.Item;
public class Inventory
{
    private static readonly List<Item> Items = [
        new Item("A1", "Soda", 700.00m, 63),
        new Item("B3", "chips", 800.00m, 24),
        new Item("C4", "Chocolate", 559.99m, 42),
        new Item("G8", "Popcorn", 1200.50m, 32)
    ];
    public static void DisplayAvailableItems()
    {
        // 1. Print a header line for context
        Console.WriteLine("------------------------------------------------------");
        Console.WriteLine($"| {"Code", -6} | {"Name",-15} | {"Price",-12} | {"Quantity",-8} |");
        Console.WriteLine("------------------------------------------------------");

        // 2. Print items with matching fixed widths
        foreach (Item item in Items)
        {
            Console.WriteLine($"| {item.Code,-6} | {item.Name,-15} | {item.Price,-12:C} | {item.Quantity,-8} |");
        }
        Console.WriteLine("------------------------------------------------------");
    }

    public static Item? FindByCode(string code)
    {
        foreach (Item item in Items)
        {
            if (item.Code == code)
            {
                return item;
            }
        }

        return null;
    }

}