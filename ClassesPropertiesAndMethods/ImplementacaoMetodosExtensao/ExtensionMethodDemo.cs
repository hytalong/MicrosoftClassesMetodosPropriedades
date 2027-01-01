namespace ExtensionMethodDemo;

using ExtensionMethodDemo.PersonNamespace;
using ExtensionMethodDemo.PersonExtensionsNamespace;

class ExtensionMethodDemoProgram
{
    static void Main(string[] args)
    {
        // Create instances of the Person class
        Person person1 = new Person { FirstName = "FName1", LastName = "LName1", Age = 25 };
        Person person2 = new Person { FirstName = "FName2", LastName = "LName2", Age = 16 };

        // Use the methods of the Person class
        person1.Introduce();
        person2.Introduce();

        // Use the extension methods
        person1.DisplayFullName();
        Console.WriteLine($"Is {person1.FirstName} an adult? {person1.IsAdult()}");

        person2.DisplayFullName();
        Console.WriteLine($"Is {person2.FirstName} an adult? {person2.IsAdult()}");

        // Use the extension method that attempts to override Introduce
        person1.Introduce("Hello");
        person2.Introduce("Greetings");
    }
}

// Output:
//     Hi, I'm FName1 LName1, and I'm 25 years old.
//     Hi, I'm FName2 LName2, and I'm 16 years old.
//     Full Name: FName1 LName1
//     Is FName1 an adult? True
//     Full Name: FName2 LName2
//     Is FName2 an adult? False
//     Hello, I'm FName1 LName1, and I'm 25 years old.
//     Greetings, I'm FName2 LName2, and I'm 16 years old.
