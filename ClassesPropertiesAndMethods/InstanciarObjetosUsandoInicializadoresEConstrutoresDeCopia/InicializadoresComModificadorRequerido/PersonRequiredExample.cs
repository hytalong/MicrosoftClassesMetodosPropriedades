namespace InicializadoresComModificadorRequerido;

public class Person
{
    // A propriedade 'FirstName' é opcional e tem um valor padrão de string vazia.
    // A propriedade 'LastName' é obrigatória e deve ser inicializada durante a criação do objeto.
    public string FirstName { get; set; } = string.Empty;
    public required string LastName { get; set; }
}

class PersonRequiredExample
{
    public static void TestPersonRequired()
    {
        // Você pode criar uma nova instância da classe Person usando ambas as propriedades.
        var friend1 = new Person() { FirstName = "Lisa", LastName = "Yeh" };
        Console.WriteLine($"Olá, {friend1.FirstName} {friend1.LastName}!");

        // Você pode criar uma nova instância da classe Person usando apenas a propriedade LastName.
        var friend2 = new Person() { LastName = "Yeh" };
        Console.WriteLine($"Olá, {friend2.FirstName} {friend2.LastName}!");

        // Você pode atribuir um valor diferente às propriedades após o objeto ser criado.
        friend2.FirstName = "Sandy";
        friend2.LastName = "Chen";
        Console.WriteLine($"Olá, {friend2.FirstName} {friend2.LastName}!");

        // Erro de compilador: A propriedade obrigatória 'LastName' deve ser inicializada.
        // var friend3 = new Person() { FirstName = "Lisa"};
        // var friend4 = new Person();
    }
}

// Saída esperada:
// Olá, Lisa Yeh!
// Olá,  Yeh!
// Olá, Sandy Chen!
