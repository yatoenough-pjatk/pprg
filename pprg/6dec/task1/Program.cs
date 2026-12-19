var numbers = new int[10];

Console.WriteLine("Podaj 10 liczb:");
var input = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);

for (var i = 0; i < numbers.Length; i++)
{
    numbers[i] = int.Parse(input[i]);
}

var sum = 0;
var min = numbers[0];
var max = numbers[0];
var maxIndex = 0;

for (var i = 0; i < numbers.Length; i++)
{
    sum += numbers[i];

    if (numbers[i] > max)
    {
        max = numbers[i];
        maxIndex = i;
    }

    if (numbers[i] < min)
    {
        min = numbers[i];
    }
}

var average = (double)sum / numbers.Length;
var aboveAverage = new List<int>();

foreach (var number in numbers)
{
    if (number > average)
    {
        aboveAverage.Add(number);
    }
}

Console.WriteLine($"Tablica: {string.Join(' ', numbers)}");
Console.WriteLine($"Suma: {sum}");
Console.WriteLine($"Średnia: {average}");
Console.WriteLine($"Największa liczba: {max}");
Console.WriteLine($"Najmniejsza liczba: {min}");
Console.WriteLine($"Indeks największej liczby: {maxIndex}");
Console.WriteLine();
Console.WriteLine("Liczby większe od średniej:");
Console.WriteLine(string.Join(' ', aboveAverage));
