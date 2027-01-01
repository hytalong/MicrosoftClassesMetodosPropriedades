namespace ModificadoresDeAcessoEmPropriedades;

public class Person
{
    public string? FirstName { get; private set; }

    // Omitted for brevity.
}

class Example1
{
    static void Main()
    {
        Person person = new Person();
        // This would cause a compilation error because FirstName setter is private:
        // person.FirstName = "John";

        Console.WriteLine("FirstName property has private setter - cannot be set outside the class");
    }
}
