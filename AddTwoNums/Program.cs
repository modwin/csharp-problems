using System;

var cin = Console.ReadLine();

int sum = 0;
String numString = "";
int lastInt = 0;
foreach (var c in cin!)
{
    if (char.IsWhiteSpace(c))
    {
        sum += lastInt;
        numString = "";
    }
    else
    {
        numString = string.Concat(numString, c);
        lastInt = int.Parse(numString);
    }
}

Console.WriteLine(sum + lastInt);



