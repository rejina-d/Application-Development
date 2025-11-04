// Task 4
class Program
{
    static void Main()
    {
        int[] array = { 6, 7, 8, 9, 10 };

        // Array.Sort()
        Array.Sort(array);
        Console.WriteLine("Sorted array:");
        foreach (int num in array)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine("\n");

        // Array.Reverse()
        Array.Reverse(array);
        Console.WriteLine("Reversed array:");
        foreach (int num in array)
        {
            Console.Write(num + " ");
        }
        Console.WriteLine("\n");

        // Loop to print elements
        Console.WriteLine("Elements using for loop:");
        for (int i = 0; i < array.Length; i++)
        {
            Console.WriteLine(array[i]);
        }

        // Array.IndexOf() to find the position of specific element
        int index = Array.IndexOf(array, 9);
        Console.WriteLine("\nIndex of 9 is: " + index);
    }
}
