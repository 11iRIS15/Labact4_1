using System;
using System.Collections.Generic;

class Activity1
{
    static void Main()
    {
        List<string> names = new List<string>();
        string input;

        Console.WriteLine("Enter student names (type 'done' to finish):");
        while (true)
        {
            input = Console.ReadLine();
            if (input.ToLower() == "done")
                break;
            names.Add(input);
        }

        Console.WriteLine("\nPresent Students (UPPERCASE):");
        int aCount = 0;
        foreach (string name in names)
        {
            string upper = name.ToUpper();
            Console.WriteLine(upper);
            if (upper.StartsWith("A"))
                aCount++;
        }

        Console.WriteLine($"Names starting with 'A': {aCount}");
    }
}

