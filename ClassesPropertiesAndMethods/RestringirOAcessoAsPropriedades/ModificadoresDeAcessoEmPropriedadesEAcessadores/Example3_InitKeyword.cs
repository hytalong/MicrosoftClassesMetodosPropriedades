namespace ModificadoresDeAcessoEmPropriedades;

public class PersonWithInitKeyword
{
    public PersonWithInitKeyword() { }
    public PersonWithInitKeyword(string firstName) => FirstName = firstName;

    public string? FirstName { get; init; }

    // Omitted for brevity.
}

class Example3
{
    static void Main()
    {
        // Can only set during initialization
        PersonWithInitKeyword person = new PersonWithInitKeyword { FirstName = "John" };
        Console.WriteLine($"FirstName: {person.FirstName}");

        // This would cause a compilation error after initialization:
        // person.FirstName = "Jane";
    }
}
