namespace InicializadoresDeObjetos;

public class Cat
{
    // Propriedades implementadas automaticamente.
    public int Age { get; set; }
    public string? Name { get; set; }

    // Construtor sem parâmetros
    public Cat()
    {
    }

    // Construtor com um parâmetro
    public Cat(string name)
    {
        this.Name = name;
    }

    public override string ToString() => $"Cat: Name={Name}, Age={Age}";
}

class CatExample
{
    public static void TestCatInitializer()
    {
        // Declarar e instanciar um novo objeto Cat usando inicializador de objeto.
        Cat cat = new Cat { Age = 10, Name = "Fluffy" };
        Console.WriteLine(cat);

        // Declarar e instanciar um novo objeto Cat usando construtor e inicializador de objeto.
        Cat sameCat = new Cat("Fluffy") { Age = 10 };
        Console.WriteLine(sameCat);
    }
}
