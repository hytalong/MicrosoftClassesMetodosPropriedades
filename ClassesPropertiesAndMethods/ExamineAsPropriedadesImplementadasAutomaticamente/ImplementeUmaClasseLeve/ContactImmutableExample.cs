namespace ImplementeUmaClasseLeve;

// This class is immutable. After an object is created,
// it can't be modified from outside the class. It uses a
// constructor to initialize its properties.
class ContactImmutable
{
    // Read-only property.
    public string Name { get; }

    // Read-write property with a private set accessor.
    public string Address { get; private set; }

    // Public constructor.
    public ContactImmutable(string contactName, string contactAddress)
    {
        Name = contactName;
        Address = contactAddress;
    }

    // Address is assignable here via private setter.
    public void ChangeAddress(string newAddress) => Address = newAddress;
}

class ContactImmutableExample
{
    static void Main()
    {
        var contact = new ContactImmutable("Jane Smith", "789 Oak Ave.");
        Console.WriteLine($"Name: {contact.Name}");
        Console.WriteLine($"Address: {contact.Address}");

        contact.ChangeAddress("999 Pine Rd.");
        Console.WriteLine($"New Address: {contact.Address}");
    }
}
