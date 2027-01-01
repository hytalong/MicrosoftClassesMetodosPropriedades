namespace ImplementeUmaClasseLeve;

class Contact
{
    public string Name { get; }
    public string Address { get; private set; }

    public Contact(string contactName, string contactAddress)
    {
        // Both properties are accessible in the constructor.
        Name = contactName;
        Address = contactAddress;
    }

    // Name isn't assignable here. This will generate a compile error.
    //public void ChangeName(string newName) => Name = newName;

    // Address is assignable here.
    public void ChangeAddress(string newAddress) => Address = newAddress;
}

class ContactExample
{
    static void Main()
    {
        var contact = new Contact("John Doe", "123 Main St.");
        Console.WriteLine($"Name: {contact.Name}");
        Console.WriteLine($"Address: {contact.Address}");

        // Change address
        contact.ChangeAddress("456 Elm St.");
        Console.WriteLine($"New Address: {contact.Address}");

        // This would cause a compile error:
        // contact.Name = "Jane Doe";
    }
}
