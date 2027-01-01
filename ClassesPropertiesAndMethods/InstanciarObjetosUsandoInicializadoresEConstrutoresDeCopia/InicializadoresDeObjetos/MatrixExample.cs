namespace InicializadoresDeIndice;

public class Matrix
{
    // Uma matriz interna que armazena os valores
    private double[,] storage = new double[3, 3];

    // Indexador para acessar elementos da matriz
    public double this[int row, int column]
    {
        // A matriz incorporada lançará exceções fora do intervalo conforme apropriado.
        get { return storage[row, column]; }
        set { storage[row, column] = value; }
    }

    public override string ToString()
    {
        string result = "[\n";
        for (int i = 0; i < 3; i++)
        {
            result += "  ";
            for (int j = 0; j < 3; j++)
            {
                result += $"{storage[i, j]:F1} ";
            }
            result += "\n";
        }
        result += "]";
        return result;
    }
}

class MatrixExample
{
    public static void TestMatrixInitializer()
    {
        // Criar uma matriz identidade usando inicializador de índice
        var identity = new Matrix
        {
            [0, 0] = 1.0,
            [0, 1] = 0.0,
            [0, 2] = 0.0,

            [1, 0] = 0.0,
            [1, 1] = 1.0,
            [1, 2] = 0.0,

            [2, 0] = 0.0,
            [2, 1] = 0.0,
            [2, 2] = 1.0,
        };

        Console.WriteLine("Matriz Identidade:");
        Console.WriteLine(identity);
    }
}
