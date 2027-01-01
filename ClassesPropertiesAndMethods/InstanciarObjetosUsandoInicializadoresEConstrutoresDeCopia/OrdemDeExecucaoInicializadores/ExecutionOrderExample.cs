namespace OrdemDeExecucaoInicializadores;

public class Dog
{
    private int age;
    private string name = string.Empty;

    // Construtor com parâmetro (não sem parâmetros)
    public Dog(int age)
    {
        Console.WriteLine(">>> Olá, do construtor não-sem-parâmetros do Dog");
        this.age = age;
    }

    // Propriedade obrigatória
    public required string Name
    {
        get { return name; }

        set
        {
            Console.WriteLine(">>> Olá, do setter da propriedade obrigatória 'Name' do Dog");
            name = value;
        }
    }
}

public class Person
{
    private string firstName = string.Empty;
    private string lastName = string.Empty;
    private string city = string.Empty;

    // Construtor sem parâmetros
    public Person()
    {
        Console.WriteLine(">>> Olá, do construtor sem-parâmetros de Person");
    }

    // Propriedade obrigatória
    public required string FirstName
    {
        get { return firstName; }

        set
        {
            Console.WriteLine(">>> Olá, do setter da propriedade obrigatória 'FirstName' de Person");
            firstName = value;
        }
    }

    // Propriedade com acessador init
    public string LastName
    {
        get { return lastName; }

        init
        {
            Console.WriteLine(">>> Olá, do setter (init) da propriedade 'LastName' de Person");
            lastName = value;
        }
    }

    // Propriedade comum
    public string City
    {
        get { return city; }

        set
        {
            Console.WriteLine(">>> Olá, do setter da propriedade comum 'City' de Person");
            city = value;
        }
    }
}

class ExecutionOrderExample
{
    public static void TestExecutionOrder()
    {
        Console.WriteLine("--- Criando Person ---");
        new Person 
        { 
            FirstName = "Lisa", 
            LastName = "Yeh", 
            City = "desconhecida" 
        };

        Console.WriteLine();
        Console.WriteLine("--- Criando Dog ---");
        new Dog(2) 
        { 
            Name = "Oscar" 
        };
    }
}

// Saída esperada:
// --- Criando Person ---
// >>> Olá, do construtor sem-parâmetros de Person
// >>> Olá, do setter da propriedade obrigatória 'FirstName' de Person
// >>> Olá, do setter (init) da propriedade 'LastName' de Person
// >>> Olá, do setter da propriedade comum 'City' de Person
//
// --- Criando Dog ---
// >>> Olá, do construtor não-sem-parâmetros do Dog
// >>> Olá, do setter da propriedade obrigatória 'Name' do Dog
