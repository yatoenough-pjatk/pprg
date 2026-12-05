Console.Write("Podaj N: ");

var n = int.Parse(Console.ReadLine()!);
var by3 = new List<int>();
var by5 = new List<int>();
var by3And5 = new List<int>();

for (var i = 1; i <= n; i++)
{
    if (i % 3 == 0)
    {
        by3.Add(i);
    }

    if (i % 5 == 0)
    {
        by5.Add(i);
    }

    if (i % 3 == 0 && i % 5 == 0)
    {
        by3And5.Add(i);
    }
}

Console.WriteLine();
Console.WriteLine($"Podzielne przez 3: {string.Join(' ', by3)}");
Console.WriteLine($"Podzielne przez 5: {string.Join(' ', by5)}");
Console.WriteLine($"Podzielne przez 3 i 5: {string.Join(' ', by3And5)}");
