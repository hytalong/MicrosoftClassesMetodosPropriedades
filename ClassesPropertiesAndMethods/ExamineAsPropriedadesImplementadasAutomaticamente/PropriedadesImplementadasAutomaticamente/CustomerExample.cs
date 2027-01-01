namespace PropriedadesImplementadasAutomaticamente;

// This class is mutable. Its data can be modified from
// outside the class.
public class Customer
{
    // Auto-implemented properties for trivial get and set
    public double TotalPurchases { get; set; }
    public string Name { get; set; }
    public int CustomerId { get; set; }

    // Constructor
    public Customer(double purchases, string name, int id)
    {
        TotalPurchases = purchases;
        Name = name;
        CustomerId = id;
    }

    // Methods
    public string GetContactInfo() { return "ContactInfo"; }
    public string GetTransactionHistory() { return "History"; }

    // .. Other methods, events, etc.
}

class AutoPropertiesExample
{
    static void Main()
    {
        // Initialize a new object.
        Customer cust1 = new Customer(4987.63, "Northwind", 90108);

        Console.WriteLine($"Customer: {cust1.Name}, ID: {cust1.CustomerId}, Total Purchases: {cust1.TotalPurchases}");

        // Modify a property.
        cust1.TotalPurchases += 499.99;

        Console.WriteLine($"After modification - Total Purchases: {cust1.TotalPurchases}");
    }
}
