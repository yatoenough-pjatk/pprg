Console.Write("Podaj N: ");

var n = int.Parse(Console.ReadLine()!);

Console.WriteLine();

for (var i = 1; i <= n; i++)
{
    Console.WriteLine($"{i} - kwadrat: {(long)i * i}");
}
