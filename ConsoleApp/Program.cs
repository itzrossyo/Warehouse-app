using static Warehouse;

internal class Program
{
    private static void Main(string[] args)
    {
        Warehouse myWarehouse = new Warehouse();
        myWarehouse.AddInitialStock();

        double filterValue = 100.0;
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\nOptions: [Search], [Add], [Remove], [Filter], [Report], [Exit]");
            string action = Console.ReadLine().ToLower();

            if (action == "exit") { isRunning = false; continue; }

            if (action == "filter")
            {
                Console.WriteLine("Enter new filter value:");
                filterValue = double.Parse(Console.ReadLine());
                myWarehouse.PrintHighValueReport(filterValue);
            }
            else if (action == "add")
            {
                Console.WriteLine("Name:"); string n = Console.ReadLine();
                Console.WriteLine("Stock:"); int s = int.Parse(Console.ReadLine());
                Console.WriteLine("Price:"); double p = double.Parse(Console.ReadLine());

                myWarehouse.AddProduct(n, s, p);
                Console.WriteLine("Added successfully!");
            }
            else if(action == "update")
            {
                Console.WriteLine("Enter product name to update:");
                string name = Console.ReadLine();
                Console.WriteLine("Enter new stock quantity:");
                int newQty = int.Parse(Console.ReadLine());

                if (myWarehouse.UpdateStock(name, newQty))
                    Console.WriteLine("Stock updated successfully!");
                else
                    Console.WriteLine("Product not found");
            }
            else if (action == "remove")
            {
                Console.WriteLine("Enter name to remove:");
                string toRemove = Console.ReadLine();
                if (myWarehouse.RemoveProduct(toRemove)) Console.WriteLine("Deleted.");
                else Console.WriteLine("Not found.");
            }
            else if (action == "report")
            {
                myWarehouse.PrintFullReport();
                myWarehouse.PrintHighValueReport(filterValue);
                Console.WriteLine($"Total Value: ${myWarehouse.CalculateTotalValue()}");
            }
            else if (action == "search")
            {
                Console.WriteLine("Enter the name of the product to search for:");
                string searchName = Console.ReadLine();

                // We ask the warehouse to find the product object for us
                Product foundItem = myWarehouse.FindProduct(searchName);

                if (foundItem != null)
                {
                    Console.WriteLine($"FOUND: {foundItem.Name} | {foundItem.Stock} units | Price: ${foundItem.Price}");
                }
                else
                {
                    Console.WriteLine("Sorry, that item is not in our inventory.");
                }
            }
        }
    }
}