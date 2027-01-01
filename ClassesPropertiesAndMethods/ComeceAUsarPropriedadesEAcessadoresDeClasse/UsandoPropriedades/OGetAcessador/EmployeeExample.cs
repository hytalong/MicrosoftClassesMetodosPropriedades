namespace UsandoPropriedades;

public class Employee
{
    private string _name = "unknown";  // the name field
    public string Name
    {
        get { return _name; }  // the Name property
    }
}

class GetAccessorExample
{
    static void Main()
    {
        Employee employee = new Employee();  // create an instance of the Employee class

        Console.Write(employee.Name);  // use the get accessor to read the value of the Name property
    }
}
