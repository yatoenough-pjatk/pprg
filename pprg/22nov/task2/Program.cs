Console.Write("Podaj liczbę: ");

var n = int.Parse(Console.ReadLine()!);
var digits = 0;
var sum = 0;

while (n > 0)
{
    sum += n % 10;
    digits++;
    n /= 10;
}

Console.WriteLine();
Console.WriteLine($"Liczba cyfr: {digits}");
Console.WriteLine($"Suma cyfr: {sum}");
