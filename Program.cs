using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Part 1 - array and user input
        // make an array of words
        string[] words = { "Hello", "Goodbye", "Thanks", "Welcome" };

        // ask user for text
        Console.WriteLine("Type something:");
        string userText = Console.ReadLine();

        // add user text to each word
        for (int i = 0; i < words.Length; i++)
        {
            words[i] = words[i] + " " + userText;
        }

        // print all words
        foreach (string w in words)
        {
            Console.WriteLine(w);
        }

        // Part 2 - infinite loop and fix
        // make a loop that runs until user types "exit"
        string input = "";
        while (true)
        {
            Console.Write("Type 'exit' to stop: ");
            input = Console.ReadLine();

            // check if user wants to stop
            if (input == "exit")
            {
                break; // this line stops the loop
            }

            // show what user typed
            Console.WriteLine("You typed: " + input);
        }

        // Part 3 - < and <= loops
        Console.WriteLine("Loop with <");
        // loop runs while i is less than 5
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine(i);
        }

        Console.WriteLine("Loop with <=");
        // loop runs while i is less than or equal to 5
        for (int i = 0; i <= 5; i++)
        {
            Console.WriteLine(i);
        }

        // Part 4 - search in a list
        // make a list with unique items
        List<string> fruits = new List<string> { "apple", "banana", "cherry", "mango" };

        // ask user what to search for
        Console.WriteLine("Search for a fruit:");
        string search = Console.ReadLine();
        bool found = false;

        // go through the list
        for (int i = 0; i < fruits.Count; i++)
        {
            // check if it matches
            if (fruits[i] == search)
            {
                Console.WriteLine(search + " found at index " + i);
                found = true;
                break; // stop after we find one
            }
        }

        // if not found
        if (!found)
        {
            Console.WriteLine("Not on the list");
        }

        // Part 5 - list with duplicates
        // make a list with some same items
        List<string> animals = new List<string> { "cat", "dog", "bird", "dog", "fish" };

        // ask user what to search for
        Console.WriteLine("Search for an animal:");
        string look = Console.ReadLine();
        bool seen = false;

        // loop through list
        for (int i = 0; i < animals.Count; i++)
        {
            // check each item
            if (animals[i] == look)
            {
                Console.WriteLine(look + " found at index " + i);
                seen = true;
            }
        }

        // if nothing found
        if (!seen)
        {
            Console.WriteLine("Not on the list");
        }

        // Part 6 - check duplicates
        // make a list with repeats
        List<string> letters = new List<string> { "A", "B", "C", "D", "C" };

        // make a new list to remember what we saw
        List<string> seenLetters = new List<string>();

        // go through each letter
        foreach (string l in letters)
        {
            // if letter already seen
            if (seenLetters.Contains(l))
            {
                Console.WriteLine(l + " - this item is a duplicate");
            }
            else
            {
                // first time we see it
                Console.WriteLine(l + " - this item is unique");
                seenLetters.Add(l);
            }
        }

        // end program
        Console.WriteLine("Done!");
        Console.ReadKey();
    }
}
