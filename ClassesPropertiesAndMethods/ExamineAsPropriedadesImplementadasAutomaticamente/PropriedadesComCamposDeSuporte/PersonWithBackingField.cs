namespace PropriedadesComCamposDeSuporte;

public class PersonWithBackingField
{
    private string? _firstName;
    public string? FirstName
    {
        get => _firstName;
        set
        {
            _firstName = value;
            _fullName = null;
        }
    }

    private string? _lastName;
    public string? LastName
    {
        get => _lastName;
        set
        {
            _lastName = value;
            _fullName = null;
        }
    }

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

class PersonWithBackingFieldExample
{
    static void Main()
    {
        var person = new PersonWithBackingField { FirstName = "Jane", LastName = "Smith" };
        Console.WriteLine($"First Name: {person.FirstName}");
        Console.WriteLine($"Last Name: {person.LastName}");
        Console.WriteLine($"Full Name: {person.FullName}");

        // Change first name and see that _fullName is reset
        person.FirstName = "Janet";
        Console.WriteLine($"After change - Full Name: {person.FullName}");
    }
}
