using System;
using System.Collections.Generic;
string input = Console.ReadLine()!;
string[] words = input.Split(' ');

List<string> eWords = new List<string>();

foreach (string word in words)
{
    if (word.Contains('e'))
    {
        eWords.Add(word);
    }
}

if (eWords.Count > 0)
{
    Console.WriteLine(string.Join(" ", eWords));
}
else
{
    Console.WriteLine("oh noes");
}