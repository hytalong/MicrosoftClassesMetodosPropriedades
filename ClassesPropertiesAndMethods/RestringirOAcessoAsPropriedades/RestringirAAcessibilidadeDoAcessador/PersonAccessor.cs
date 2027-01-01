namespace RestringirAcessibilidadeDoAcessador;

public class PersonAccessor
{
    private string _name = "Hello";

    public string Name
    {
        get
        {
            return _name;
        }
        protected set
        {
            _name = value;
        }
    }
}

class DerivedPerson : PersonAccessor
{
    public void SetName(string name)
    {
        // Can access protected setter from derived class
        Name = name;
    }
}

class TestAccessor
{
    static void Main()
    {
        PersonAccessor person = new PersonAccessor();

        // Can access the getter
        Console.WriteLine($"Name: {person.Name}");

        // This would cause a compilation error because setter is protected:
        // person.Name = "World";

        DerivedPerson derivedPerson = new DerivedPerson();
        derivedPerson.SetName("NewName");
        Console.WriteLine($"Derived Person Name: {derivedPerson.Name}");
    }
}
