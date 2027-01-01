namespace ValoresDeRetorno;

class SimpleMath
{
    public int AddTwoNumbers(int number1, int number2) =>
        number1 + number2;

    public int SquareANumber(int number) =>
        number * number;
}

class SimpleMathExtension
{
    public int DivideTwoNumbers(int number1, int number2)
    {
        return number1 / number2;
    }
}

class ReturnValuesExample
{
    public static void TestReturnValues()
    {
        SimpleMath obj = new SimpleMath();
        SimpleMathExtension obj2 = new SimpleMathExtension();

        // Example 1: Store result in variable
        int result = obj.AddTwoNumbers(1, 2);
        result = obj.SquareANumber(result);
        // The result is 9.
        Console.WriteLine($"Result 1: {result}");

        // Example 2: Use result directly in expression
        result = obj.SquareANumber(obj.AddTwoNumbers(1, 2));
        // The result is 9.
        Console.WriteLine($"Result 2: {result}");

        // Example 3: Use different class method
        result = obj2.DivideTwoNumbers(6, 2);
        // The result is 3.
        Console.WriteLine($"Result 3: {result}");
    }
}
