namespace InicializadoresDeObjetos;

public class StudentName
{
    // Este construtor não tem parâmetros. O construtor sem parâmetros
    // é invocado no processamento de inicializadores de objetos.
    // Você pode testar isso alterando o modificador de acesso de public para
    // private. As declarações que usam inicializadores de objetos falharão.
    public StudentName() { }

    // O seguinte construtor tem parâmetros para duas das três propriedades.
    public StudentName(string first, string last)
    {
        FirstName = first;
        LastName = last;
    }

    // Propriedades.
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int ID { get; set; }

    // Substituir o método ToString da classe Object.
    public override string ToString() => $"{FirstName}  {ID}";
}

class StudentNameExample
{
    public static void TestStudentNameInitializer()
    {
        // Declarar um StudentName usando o construtor que tem dois parâmetros.
        StudentName student1 = new StudentName("Lisa", "Yeh");
        Console.WriteLine(student1);

        // Fazer a mesma declaração usando um inicializador de objeto e enviando
        // argumentos para os nomes. O construtor sem parâmetros é invocado no
        // processamento dessa declaração, não o construtor que tem dois parâmetros.
        StudentName student2 = new StudentName
        {
            FirstName = "Sandy",
            LastName = "Zoeng"
        };
        Console.WriteLine(student2);

        // Declarar um StudentName usando um inicializador de objeto e enviando
        // um argumento apenas para a propriedade ID. Nenhum construtor correspondente é
        // necessário. Apenas o construtor sem parâmetros é usado para processar inicializadores de objetos.
        StudentName student3 = new StudentName
        {
            ID = 183
        };
        Console.WriteLine(student3);

        // Declarar um StudentName usando um inicializador de objeto e enviando
        // argumentos para todas as três propriedades. Nenhum construtor correspondente é
        // definido na classe.
        StudentName student4 = new StudentName
        {
            FirstName = "Thomas",
            LastName = "Margand",
            ID = 116
        };
        Console.WriteLine(student4);
    }
}

// Saída esperada:
// Lisa  0
// Sandy  0
//   183
// Thomas  116
