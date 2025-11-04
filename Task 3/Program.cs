//Task 3
 class Task
{
    static void Main()
    {
        // Variable declarations and initialization
        byte myByte = 20;
        short myShort = 150;
        int myInt = 1030;
        long myLong = 53000L;
        float myFloat = 4.5f;
        double myDouble = 9.023;
        decimal myDecimal = 13.12m;
        char myChar = 'A';
        bool myBool = true;

        // Type conversion
        int value = 42;
        string intToString = value.ToString(); 

        string piString = "3.14";
        double stringToDouble = Convert.ToDouble(piString); // string → double

        // Output
        Console.WriteLine("Data Types and its Values");
        Console.WriteLine($"byte: {myByte}");
        Console.WriteLine($"short: {myShort}");
        Console.WriteLine($"int: {myInt}");
        Console.WriteLine($"long: {myLong}");
        Console.WriteLine($"float: {myFloat}");
        Console.WriteLine($"double: {myDouble}");
        Console.WriteLine($"decimal: {myDecimal}");
        Console.WriteLine($"char: {myChar}");
        Console.WriteLine($"bool: {myBool}");

        Console.WriteLine("\nType Conversions");
        Console.WriteLine($"Integer 42 as string: {intToString}");
        Console.WriteLine($"\"3.14\" as double: {stringToDouble}");
    }
}