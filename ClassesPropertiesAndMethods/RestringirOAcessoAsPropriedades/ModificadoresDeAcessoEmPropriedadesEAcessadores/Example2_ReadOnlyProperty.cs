namespace ModificadoresDeAcessoEmPropriedades;

public class PersonWithInit
{
    public PersonWithInit(string firstName) => FirstName = firstName;

    public string FirstName { get; }

    // Omitted for brevity.
}

class Example2
{
    static void Main()
    {
        PersonWithInit person = new PersonWithInit("John");
        Console.WriteLine($"FirstName: {person.FirstName}");
        // This would cause a compilation error because FirstName has only getter:
        // person.FirstName = "Jane";
    }
}
