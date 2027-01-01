using ExtensionMethodDemo.PersonExtensionsNamespace;
using InicializadoresDeObjetos;
using InicializadoresDeIndice;
using InicializadoresComModificadorRequerido;
using InicializadoresComAcessadorInit;
using InicializadoresComPropriedadesTipoClasse;
using OrdemDeExecucaoInicializadores;
using ConstrutoresDeCopia;

Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
Console.WriteLine("║ Microsoft Applied Skills: Introdução a Classes,               ║");
Console.WriteLine("║ Propriedades e Métodos em C#                                  ║");
Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
Console.WriteLine();

bool continueProgram = true;

while (continueProgram)
{
    Console.WriteLine("Selecione um tópico para testar:");
    Console.WriteLine();
    Console.WriteLine("1. Optional Parameters (Parâmetros Opcionais)");
    Console.WriteLine("2. Extension Methods (Métodos de Extensão)");
    Console.WriteLine("3. Object Initializers (Inicializadores de Objetos)");
    Console.WriteLine("0. Sair");
    Console.WriteLine();
    Console.Write("Digite sua escolha (0, 1, 2 ou 3): ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            TestOptionalParameters();
            break;
        case "2":
            TestExtensionMethods();
            break;
        case "3":
            TestObjectInitializers();
            break;
        case "0":
            continueProgram = false;
            break;
        default:
            Console.WriteLine("Opção inválida. Pressione qualquer tecla para continuar...");
            Console.ReadKey();
            Console.Clear();
            break;
    }
}

Console.WriteLine("Obrigado por usar o programa de testes!");

void TestOptionalParameters()
{
    Console.Clear();
    Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
    Console.WriteLine("║ 1. OPTIONAL PARAMETERS (Parâmetros Opcionais)                  ║");
    Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
    Console.WriteLine();

    // Teste com OptionalExample
    var anExample = new ClassesPropertiesAndMethods.ExampleClass();
    anExample.ExampleMethod(1, "One", 1);
    anExample.ExampleMethod(2, "Two");
    anExample.ExampleMethod(3);

    Console.WriteLine();

    var anotherExample = new ClassesPropertiesAndMethods.ExampleClass("Provided name");
    anotherExample.ExampleMethod(1, "One", 1);
    anotherExample.ExampleMethod(2, "Two");
    anotherExample.ExampleMethod(3);

    Console.WriteLine();
    anExample.ExampleMethod(3, optionalint: 4);

    Console.WriteLine();
    Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
    Console.ReadKey();
    Console.Clear();
}

void TestExtensionMethods()
{
    Console.Clear();
    Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
    Console.WriteLine("║ 2. EXTENSION METHODS (Métodos de Extensão)                     ║");
    Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
    Console.WriteLine();

    ExtensionMethodDemo.PersonNamespace.Person person1 = new ExtensionMethodDemo.PersonNamespace.Person 
    { 
        FirstName = "FName1", 
        LastName = "LName1", 
        Age = 25 
    };
    ExtensionMethodDemo.PersonNamespace.Person person2 = new ExtensionMethodDemo.PersonNamespace.Person 
    { 
        FirstName = "FName2", 
        LastName = "LName2", 
        Age = 16 
    };

    person1.Introduce();
    person2.Introduce();

    person1.DisplayFullName();
    Console.WriteLine($"Is {person1.FirstName} an adult? {person1.IsAdult()}");

    person2.DisplayFullName();
    Console.WriteLine($"Is {person2.FirstName} an adult? {person2.IsAdult()}");

    person1.Introduce("Hello");
    person2.Introduce("Greetings");

    Console.WriteLine();
    Console.WriteLine("Pressione qualquer tecla para voltar ao menu...");
    Console.ReadKey();
    Console.Clear();
}

void TestObjectInitializers()
{
    bool continueInitializers = true;

    while (continueInitializers)
    {
        Console.Clear();
        Console.WriteLine("╔════════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║ 3. OBJECT INITIALIZERS (Inicializadores de Objetos)            ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════════════╝");
        Console.WriteLine();
        Console.WriteLine("Selecione um subtópico:");
        Console.WriteLine();
        Console.WriteLine("1. Inicializadores de Objetos Básicos (Cat Example)");
        Console.WriteLine("2. Inicializadores com Múltiplas Propriedades (StudentName)");
        Console.WriteLine("3. Inicializadores de Índice (Matrix)");
        Console.WriteLine("4. Inicializadores com Indexação Customizada (Baseball Team)");
        Console.WriteLine("5. Inicializadores com Modificador Required");
        Console.WriteLine("6. Inicializadores com Acessador Init");
        Console.WriteLine("7. Inicializadores com Propriedades de Tipo Classe");
        Console.WriteLine("8. Ordem de Execução dos Inicializadores");
        Console.WriteLine("9. Construtores de Cópia");
        Console.WriteLine("0. Voltar ao menu principal");
        Console.WriteLine();
        Console.Write("Digite sua escolha: ");

        string? subChoice = Console.ReadLine();

        switch (subChoice)
        {
            case "1":
                Console.Clear();
                Console.WriteLine("--- Inicializadores de Objetos Básicos ---");
                CatExample.TestCatInitializer();
                break;
            case "2":
                Console.Clear();
                Console.WriteLine("--- Inicializadores com Múltiplas Propriedades ---");
                StudentNameExample.TestStudentNameInitializer();
                break;
            case "3":
                Console.Clear();
                Console.WriteLine("--- Inicializadores de Índice (Matrix) ---");
                MatrixExample.TestMatrixInitializer();
                break;
            case "4":
                Console.Clear();
                Console.WriteLine("--- Inicializadores com Indexação Customizada ---");
                BaseballTeamExample.TestBaseballTeamInitializer();
                break;
            case "5":
                Console.Clear();
                Console.WriteLine("--- Inicializadores com Modificador Required ---");
                PersonRequiredExample.TestPersonRequired();
                break;
            case "6":
                Console.Clear();
                Console.WriteLine("--- Inicializadores com Acessador Init ---");
                PersonInitExample.TestPersonInit();
                break;
            case "7":
                Console.Clear();
                Console.WriteLine("--- Inicializadores com Propriedades de Tipo Classe ---");
                EmbeddedClassTypeExample.TestEmbeddedClassType();
                break;
            case "8":
                Console.Clear();
                Console.WriteLine("--- Ordem de Execução dos Inicializadores ---");
                ExecutionOrderExample.TestExecutionOrder();
                break;
            case "9":
                Console.Clear();
                Console.WriteLine("--- Construtores de Cópia ---");
                TestPerson.TestCopyConstructor();
                break;
            case "0":
                continueInitializers = false;
                break;
            default:
                Console.WriteLine("Opção inválida.");
                break;
        }

        if (subChoice != "0")
        {
            Console.WriteLine();
            Console.WriteLine("Pressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}
