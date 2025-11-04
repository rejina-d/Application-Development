//Task 6
class Program
{
    static void Main()
    {
    
        List<string> fruits = new List<string>() { "Kiwi", "Pineapple", "Litchi" };

        fruits.Add("Orange");

        fruits.Remove("Litchi");

        Console.WriteLine("Fruits in the list:");
        foreach (string fruit in fruits)
        {
            Console.WriteLine(fruit);
        }

        Dictionary<int, string> fruitDict = new Dictionary<int, string>()
        {
            {1, "Kiwi"},
            {2, "Pineapple"},
            {3, "Litchi"}
        };

        fruitDict.Add(4, "Orange");

        Console.WriteLine("\nFruits in the dictionary:");
        foreach (KeyValuePair<int, string> keyvaluepair in fruitDict)
        {
            Console.WriteLine("ID: " + keyvaluepair.Key + ", Fruit: " + keyvaluepair.Value);
        }
    }
}
