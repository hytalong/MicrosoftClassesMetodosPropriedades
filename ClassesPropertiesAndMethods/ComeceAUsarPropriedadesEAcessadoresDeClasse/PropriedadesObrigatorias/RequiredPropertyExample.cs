namespace PropriedadesObrigatorias;

using System.Diagnostics.CodeAnalysis;

public class PersonRequired
{
    public PersonRequired() { }

    [SetsRequiredMembers]
    public PersonRequired(string firstName) => FirstName = firstName;

    public required string FirstName { get; init; }

    // Omitted for brevity.
}

class RequiredPropertyExample
{
    static void Main()
    {
        // Create with constructor that initializes FirstName
        var aPerson = new PersonRequired("PersonName");
        Console.WriteLine($"Person 1 - FirstName: {aPerson.FirstName}");

        // Create with property initializer
        var bPerson = new PersonRequired { FirstName = "PersonName" };
        Console.WriteLine($"Person 2 - FirstName: {bPerson.FirstName}");

        // This would cause a compile error because FirstName is required:
        // aPerson = new PersonRequired();
        // Error CS9035: Required member `Person.FirstName` must be set:

        Console.WriteLine("All required properties have been set successfully!");
    }
}
