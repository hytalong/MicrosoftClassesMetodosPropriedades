namespace PropriedadesDeSuportoDeCampo;

public class PersonFieldScoped
{
    public string? FirstName 
    { 
        get;
        set => field = value?.Trim(); 
    }

    public string? LastName
    {
        get;
        set => field = value?.Trim();
    }

    // Omitted for brevity.
}

class FieldScopedPropertyExample
{
    static void Main()
    {
        var person = new PersonFieldScoped();

        // Set with leading/trailing spaces
        person.FirstName = "  John  ";
        person.LastName = "  Doe  ";

        // Output shows trimmed values
        Console.WriteLine($"First Name: '{person.FirstName}'");
        Console.WriteLine($"Last Name: '{person.LastName}'");
    }
}
