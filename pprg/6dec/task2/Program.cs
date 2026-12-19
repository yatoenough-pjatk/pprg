var numbers = new int[8];

Console.WriteLine("Podaj 8 liczb całkowitych:");
var input = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);

for (var i = 0; i < numbers.Length; i++)
{
    numbers[i] = int.Parse(input[i]);
}

Console.WriteLine($"Tablica początkowa: {string.Join(' ', numbers)}");

var last = numbers[numbers.Length - 1];
for (var i = numbers.Length - 1; i > 0; i--)
{
    numbers[i] = numbers[i - 1];
}

numbers[0] = last;

Console.WriteLine($"Tablica po przesunięciu: {string.Join(' ', numbers)}");
