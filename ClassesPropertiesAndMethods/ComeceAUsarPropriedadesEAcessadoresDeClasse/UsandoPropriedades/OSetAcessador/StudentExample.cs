namespace UsandoPropriedades;

class Student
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

class SetAccessorExample
{
    static void Main()
    {
        var student = new Student();
        student.Name = "StudentName";  // the set accessor is invoked here

        Console.Write(student.Name);  // the get accessor is invoked here
    }
}
