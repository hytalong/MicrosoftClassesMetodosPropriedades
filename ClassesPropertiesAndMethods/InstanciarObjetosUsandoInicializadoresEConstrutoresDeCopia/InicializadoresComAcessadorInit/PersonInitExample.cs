namespace InicializadoresComAcessadorInit;

public class Person
{
    public string FirstName { get; set; } = "desconhecido";
    public string LastName { get; init; } = "desconhecido";
}

class PersonInitExample
{
    public static void TestPersonInit()
    {
        // Você pode criar uma nova instância da classe Person com qualquer combinação de propriedades.
        var friend0 = new Person();
        var friend1 = new Person() { FirstName = "Lisa" };
        var friend2 = new Person() { LastName = "Yeh" };
        var friend3 = new Person() { FirstName = "Lisa", LastName = "Yeh" };

        Console.WriteLine($"Olá, {friend0.FirstName} {friend0.LastName}!");
        Console.WriteLine($"Olá, {friend1.FirstName} {friend1.LastName}!");
        Console.WriteLine($"Olá, {friend2.FirstName} {friend2.LastName}!");
        Console.WriteLine($"Olá, {friend3.FirstName} {friend3.LastName}!");

        // Você pode atribuir um valor diferente à propriedade FirstName após o objeto ser criado,
        // mas NÃO à propriedade LastName (que tem o acessador init).
        friend3.FirstName = "Sandy";

        // Erro de compilador:
        // Error CS8852: A propriedade 'init' 'Person.LastName' só pode ser atribuída em um inicializador de objeto,
        //               ou em 'this' ou 'base' em um construtor de instância ou um acessador 'init'.
        // friend3.LastName = "Chen";

        Console.WriteLine($"Olá, {friend3.FirstName} {friend3.LastName}!");
    }
}

// Saída esperada:
// Olá,  desconhecido!
// Olá, Lisa desconhecido!
// Olá,  Yeh!
// Olá, Lisa Yeh!
// Olá, Sandy Yeh!
