namespace PropriedadesImplementadasAutomaticamente;

// Example 1: Auto-property with initializer
public class Person1
{
    public string FirstName { get; set; } = "FirstName";
}

// Example 2: Auto-property with validation using 'field' keyword (C# 13+)
public class Person2
{
    public string FirstName
    {
        get;
        set
        {
            field = (string.IsNullOrWhiteSpace(value) is false
                ? value
                : throw new ArgumentException(nameof(value), "First name can't be whitespace or null"));
        }
    } = "FirstName";
}

class AutoPropertyInitializersExample
{
    static void Main()
    {
        // Example 1: Simple auto-property
        var person1 = new Person1();
        Console.WriteLine($"Person1 FirstName (default): {person1.FirstName}");
        person1.FirstName = "John";
        Console.WriteLine($"Person1 FirstName (after change): {person1.FirstName}");

        // Example 2: Auto-property with validation
        var person2 = new Person2();
        Console.WriteLine($"Person2 FirstName (default): {person2.FirstName}");

        person2.FirstName = "Jane";
        Console.WriteLine($"Person2 FirstName (after valid change): {person2.FirstName}");

        try
        {
            person2.FirstName = "";  // This will throw an exception
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
