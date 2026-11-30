using System;

string input = Console.ReadLine()!;
string[] parts = input.Split(' ');

int sum = 0;

for (int i = 0; i < parts.Length; i++)
{
    sum += int.Parse(parts[i]);
}

Console.WriteLine(sum);


