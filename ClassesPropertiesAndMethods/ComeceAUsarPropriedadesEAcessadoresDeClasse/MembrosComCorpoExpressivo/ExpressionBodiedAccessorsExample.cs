namespace MembrosComCorpoExpressivoPropriedades;

// Before: Using traditional get/set accessors
class StudentTraditional
{
    private string? _name;  // the name field
    public string Name    // the Name property
    {
        get
        {
            return _name != null ? _name : "NA";
        }
        set
        {
            _name = value;
        }
    }
}

// After: Using expression-bodied members
class StudentExpression
{
    private string? _name;  // the name field
    public string Name    // the Name property
    {
        get => _name ?? "NA";
        set => _name = value;
    }
}

class ExpressionBodiedAccessorsExample
{
    static void Main()
    {
        // Traditional approach
        var student1 = new StudentTraditional();
        Console.WriteLine($"Traditional Student Name: {student1.Name}");
        student1.Name = "John";
        Console.WriteLine($"After setting - Traditional Student Name: {student1.Name}");

        Console.WriteLine();

        // Expression-bodied approach
        var student2 = new StudentExpression();
        Console.WriteLine($"Expression Student Name: {student2.Name}");
        student2.Name = "Jane";
        Console.WriteLine($"After setting - Expression Student Name: {student2.Name}");
    }
}
