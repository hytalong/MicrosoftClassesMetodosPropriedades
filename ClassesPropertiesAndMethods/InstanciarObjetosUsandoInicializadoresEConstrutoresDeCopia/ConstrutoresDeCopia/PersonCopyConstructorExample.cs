namespace ConstrutoresDeCopia;

public sealed class Person
{
    // Construtor de cópia - cria uma nova instância copiando os valores de outra instância.
    // Este construtor cria uma cópia profunda do objeto.
    public Person(Person previousPerson)
    {
        Name = previousPerson.Name;
        Age = previousPerson.Age;
    }

    // Construtor de instância - cria uma nova instância com valores iniciais fornecidos.
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public int Age { get; set; }

    public string Name { get; set; }

    // Método que retorna os detalhes da pessoa
    public string Details()
    {
        return Name + " tem " + Age.ToString() + " anos";
    }

    public override string ToString() => Details();

    // Versão alternativa: construtor de cópia que chama o construtor de instância
    // Este é um padrão menos comum mas também válido:
    // public Person(Person previousPerson)
    //     : this(previousPerson.Name, previousPerson.Age)
    // {
    // }
}

class TestPerson
{
    public static void TestCopyConstructor()
    {
        // Criar um objeto Person usando o construtor de instância.
        Person person1 = new Person("Lisa", 40);
        Console.WriteLine($"person1: {person1}");

        // Criar outro objeto Person, copiando person1.
        Person person2 = new Person(person1);
        Console.WriteLine($"person2 (cópia de person1): {person2}");

        Console.WriteLine();
        Console.WriteLine("--- Modificando as idades ---");

        // Alterar a idade de cada pessoa.
        person1.Age = 39;
        person2.Age = 41;

        // Alterar o nome de person2.
        person2.Name = "Sandy";

        Console.WriteLine();

        // Mostrar detalhes para verificar que os campos de nome e idade são distintos.
        Console.WriteLine($"Depois das alterações:");
        Console.WriteLine(person1.Details());
        Console.WriteLine(person2.Details());

        Console.WriteLine();

        // Demonstrar que são objetos independentes
        Console.WriteLine("--- Verificação de independência ---");
        Console.WriteLine($"person1.Name == person2.Name: {person1.Name == person2.Name}");
        Console.WriteLine($"person1.Age == person2.Age: {person1.Age == person2.Age}");
        Console.WriteLine($"person1 é a mesma instância que person2: {ReferenceEquals(person1, person2)}");
    }
}

// Saída esperada:
// person1: Lisa tem 40 anos
// person2 (cópia de person1): Lisa tem 40 anos
//
// --- Modificando as idades ---
//
// Depois das alterações:
// Lisa tem 39 anos
// Sandy tem 41 anos
//
// --- Verificação de independência ---
// person1.Name == person2.Name: False
// person1.Age == person2.Age: False
// person1 é a mesma instância que person2: False
