namespace InicializadoresDeIndice;

public class BaseballTeam
{
    // Uma matriz que armazena os nomes dos jogadores em cada posição
    private string[] players = new string[9];

    private readonly List<string> positionAbbreviations = new List<string>
    {
        "P", "C", "1B", "2B", "3B", "SS", "LF", "CF", "RF"
    };

    // Indexador para acessar jogadores por posição (numérica, 1-9)
    public string this[int position]
    {
        // As posições de beisebol são 1 - 9.
        get { return players[position - 1]; }
        set { players[position - 1] = value; }
    }

    // Indexador para acessar jogadores por posição (abreviação)
    public string this[string position]
    {
        get { return players[positionAbbreviations.IndexOf(position)]; }
        set { players[positionAbbreviations.IndexOf(position)] = value; }
    }

    public void DisplayTeam()
    {
        string[] positions = { "P", "C", "1B", "2B", "3B", "SS", "LF", "CF", "RF" };
        Console.WriteLine("Escalação do time:");
        foreach (var pos in positions)
        {
            Console.WriteLine($"{pos}: {this[pos]}");
        }
    }
}

class BaseballTeamExample
{
    public static void TestBaseballTeamInitializer()
    {
        // Criar um time de beisebol usando inicializador de índice
        var team = new BaseballTeam
        {
            ["RF"] = "Lisa Yeh",
            [4] = "Sandy Zoeng",
            ["CF"] = "Thomas Margand"
        };

        Console.WriteLine("Jogador em 2B:");
        Console.WriteLine(team["2B"]);

        Console.WriteLine();
        team.DisplayTeam();
    }
}
