namespace SquareExampleDemo;

public static class SquareExample
{
    public static void Main()
    {
        // Call with an int variable.
        int num = 4;
        int productA = Square(num);

        // Call with an integer literal.
        int productB = Square(12);

        // Call with an expression that evaluates to int.
        int productC = Square(productA * 3);

        Console.WriteLine($"Square of {num} = {productA}");
        Console.WriteLine($"Square of 12 = {productB}");
        Console.WriteLine($"Square of {productA} * 3 = {productC}");
    }

    public static int Square(int i)
    {
        // Store input argument in a local variable.
        int input = i;
        return input * input;
    }
}
