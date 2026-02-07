class Warehouse
{
    // The warehouse now OWNS the inventory list
    private List<Product> _inventory = new List<Product>();

    public void AddInitialStock()
    {
        _inventory.Add(new Product("Pallet Jack", 5, 450.00));
        _inventory.Add(new Product("Barcode Scanner", 10, 120.00));
        _inventory.Add(new Product("Label Roll", 50, 5.50));
        _inventory.Add(new Product("Safety Vest", 20, 25.00));
    }

    public void AddProduct(string name, int stock, double price)
    {
        _inventory.Add(new Product(name, stock, price));
    }

    public bool RemoveProduct(string name)
    {
        Product foundItem = _inventory.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (foundItem != null)
        {
            _inventory.Remove(foundItem);
            return true;
        }
        return false;
    }

    public void PrintFullReport()
    {
        Console.WriteLine("\n--- FULL INVENTORY REPORT ---");
        foreach (Product item in _inventory)
            Console.WriteLine($"{item.Name} | {item.Stock} in stock");
    }

    public void PrintHighValueReport(double threshold)
    {
        Console.WriteLine($"\n--- ITEMS ABOVE ${threshold} ---");
        foreach (Product item in _inventory)
        {
            double value = item.Stock * item.Price;
            if (value > threshold)
                Console.WriteLine($"{item.Name} | Stock: {item.Stock} | Value: ${value}");
        }
    }

    public double CalculateTotalValue()
    {
        double total = 0;
        foreach (Product item in _inventory)
            total += (item.Stock * item.Price);
        return total;
    }

    public Product FindProduct(string name)
    {
        return _inventory.Find(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
    }

    public bool UpdateStock(string name, int newStock)
    {
        Product product = FindProduct(name);
        if (product != null)
        {
            product.Stock = newStock;
            return true;
        }
        return false;
    }

    // This should be at the very bottom of your script
    public class Product
    {
        public string Name;
        public int Stock;
        public double Price;

        public Product(string name, int stock, double price)
        {
            Name = name;
            Stock = stock;
            Price = price;
        }
    }
}