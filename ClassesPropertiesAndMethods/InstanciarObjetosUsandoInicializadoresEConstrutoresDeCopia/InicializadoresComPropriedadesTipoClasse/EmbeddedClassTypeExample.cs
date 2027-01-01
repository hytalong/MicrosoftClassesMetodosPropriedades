namespace InicializadoresComPropriedadesTipoClasse;

public class EmbeddedClassTypeA
{
    public int I { get; set; }
    public bool B { get; set; }
    public string S { get; set; } = string.Empty;
    public EmbeddedClassTypeB ClassB { get; set; } = new();

    public override string ToString() => $"{I}|{B}|{S}|||{ClassB}";

    public EmbeddedClassTypeA()
    {
        Console.WriteLine($"[Constructor] Entrando no construtor de EmbeddedClassTypeA. Valores: {this}");
        I = 3;
        B = true;
        S = "abc";
        ClassB = new() { BB = true, BI = 43 };
        Console.WriteLine($"[Constructor] Saindo do construtor de EmbeddedClassTypeA. Valores: {this}");
    }
}

public class EmbeddedClassTypeB
{
    public int BI { get; set; }
    public bool BB { get; set; }
    public string BS { get; set; } = string.Empty;

    public override string ToString() => $"{BI}|{BB}|{BS}";

    public EmbeddedClassTypeB()
    {
        Console.WriteLine($"[Constructor] Entrando no construtor de EmbeddedClassTypeB. Valores: {this}");
        BI = 23;
        BB = false;
        BS = "BBBabc";
        Console.WriteLine($"[Constructor] Saindo do construtor de EmbeddedClassTypeB. Valores: {this}");
    }
}

class EmbeddedClassTypeExample
{
    public static void TestEmbeddedClassType()
    {
        Console.WriteLine("--- Exemplo 1: Inicializador de propriedade de tipo classe (reutilizando instância) ---");
        var a = new EmbeddedClassTypeA
        {
            I = 103,
            B = false,
            ClassB = { BI = 100003 }  // Reutiliza a instância existente de ClassB
        };
        Console.WriteLine($"Depois de inicializar EmbeddedClassTypeA: {a}");

        Console.WriteLine();
        Console.WriteLine("--- Exemplo 2: Inicializador de propriedade de tipo classe (nova instância) ---");
        var a2 = new EmbeddedClassTypeA
        {
            I = 103,
            B = false,
            ClassB = new() { BI = 100003 }  // Cria uma nova instância de ClassB
        };
        Console.WriteLine($"Depois de inicializar EmbeddedClassTypeA a2: {a2}");
    }
}
