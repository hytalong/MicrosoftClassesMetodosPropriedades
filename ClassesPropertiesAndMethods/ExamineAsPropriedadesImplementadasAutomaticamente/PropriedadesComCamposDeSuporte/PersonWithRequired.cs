namespace PropriedadesComCamposDeSuporte;

using System.Diagnostics.CodeAnalysis;

public class PersonWithRequired
{
    public PersonWithRequired() { }

    [SetsRequiredMembers]
    public PersonWithRequired(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    public required string FirstName { get; init; }
    public required string LastName { get; init; }

    private string? _fullName;
    public string FullName
    {
        get
        {
            if (_fullName is null)
                _fullName = $"{FirstName} {LastName}";
            return _fullName;
        }
    }
}

class PersonWithRequiredExample
{
    static void Main()
    {
        var person = new PersonWithRequired("John", "Doe");
        Console.WriteLine($"Name: {person.FirstName} {person.LastName}");
        Console.WriteLine($"Full Name: {person.FullName}");
    }
}
