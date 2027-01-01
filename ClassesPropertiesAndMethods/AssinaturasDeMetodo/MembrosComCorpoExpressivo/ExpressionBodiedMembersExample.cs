namespace MembrosComCorpoExpressivo;

public class Point
{
    private int x;
    private int y;

    public Point(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public Point Move(int dx, int dy) => new Point(x + dx, y + dy);

    public void Print() => Console.WriteLine($"({x}, {y})");

    public override string ToString() => $"Point({x}, {y})";
}

public class Person
{
    private string first;
    private string last;

    public Person(string firstName, string lastName)
    {
        first = firstName;
        last = lastName;
    }

    // Expression-bodied property
    public string Name => first + " " + last;
}

public struct Complex
{
    private double real;
    private double imaginary;

    public Complex(double realPart, double imaginaryPart)
    {
        real = realPart;
        imaginary = imaginaryPart;
    }

    // Expression-bodied operator
    public static Complex operator +(Complex a, Complex b) => 
        new Complex(a.real + b.real, a.imaginary + b.imaginary);

    public override string ToString() => $"{real} + {imaginary}i";
}

class ExpressionBodiedMembersExample
{
    public static void TestExpressionBodied()
    {
        // Test Point
        Point p = new Point(1, 2);
        Console.WriteLine("Original Point:");
        p.Print();

        Point p2 = p.Move(3, 4);
        Console.WriteLine("After Move(3, 4):");
        p2.Print();

        // Test Person
        Person person = new Person("John", "Doe");
        Console.WriteLine($"Person Name: {person.Name}");

        // Test Complex
        Complex c1 = new Complex(1, 2);
        Complex c2 = new Complex(3, 4);
        Complex c3 = c1 + c2;
        Console.WriteLine($"Complex addition: {c1} + {c2} = {c3}");
    }
}
