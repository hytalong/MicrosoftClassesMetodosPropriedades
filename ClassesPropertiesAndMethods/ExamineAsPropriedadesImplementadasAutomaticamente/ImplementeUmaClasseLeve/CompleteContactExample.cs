namespace ImplementeUmaClasseLeve;

class CompleteContactExample
{
    static void Main()
    {
        // Some simple data sources.
        string[] names = ["Person One", "Person Two", "Person Three",
                            "Person Four", "Person Five"];
        string[] addresses = ["123 Main St.", "345 Cypress Ave.", "678 1st Ave",
                                "12 108th St.", "89 E. 42nd St."];

        // Simple query to demonstrate object creation in select clause.
        // Create ContactImmutable objects by using a constructor.
        var query1 = from i in Enumerable.Range(0, 5)
                    select new ContactImmutable(names[i], addresses[i]);

        // List elements can't be modified by client code (except via method).
        var list = query1.ToList();
        Console.WriteLine("ContactImmutable objects:");
        foreach (var contact in list)
        {
            Console.WriteLine("{0}, {1}", contact.Name, contact.Address);
        }

        Console.WriteLine("\n---\n");

        // Create Contact2 objects by using a static factory method.
        var query2 = from i in Enumerable.Range(0, 5)
                        select Contact2.CreateContact(names[i], addresses[i]);

        // Console output is identical to query1.
        var list2 = query2.ToList();
        Console.WriteLine("Contact2 objects (factory method):");
        foreach (var contact in list2)
        {
            Console.WriteLine("{0}, {1}", contact.Name, contact.Address);
        }

        // List elements can't be modified by client code.
        // This would cause a compile error:
        // list2[0].Name = "Person Six";
    }
}

/* Output:
    ContactImmutable objects:
    Person One, 123 Main St.
    Person Two, 345 Cypress Ave.
    Person Three, 678 1st Ave
    Person Four, 12 108th St.
    Person Five, 89 E. 42nd St.

    ---

    Contact2 objects (factory method):
    Person One, 123 Main St.
    Person Two, 345 Cypress Ave.
    Person Three, 678 1st Ave
    Person Four, 12 108th St.
    Person Five, 89 E. 42nd St.
*/
