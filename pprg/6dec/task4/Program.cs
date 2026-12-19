var numbers = new int[12];

Console.WriteLine("Podaj 12 liczb całkowitych:");
var input = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);

for (var i = 0; i < numbers.Length; i++)
{
    numbers[i] = int.Parse(input[i]);
}

var repeated = new List<int>();
var distinct = new List<int>();
var singleOccurrence = new List<int>();

for (var i = 0; i < numbers.Length; i++)
{
    var alreadyChecked = false;
    for (var j = 0; j < i; j++)
    {
        if (numbers[j] == numbers[i])
        {
            alreadyChecked = true;
            break;
        }
    }

    if (alreadyChecked)
    {
        continue;
    }

    distinct.Add(numbers[i]);

    var count = 0;
    foreach (var number in numbers)
    {
        if (number == numbers[i])
        {
            count++;
        }
    }

    if (count > 1)
    {
        repeated.Add(numbers[i]);
    }
    else
    {
        singleOccurrence.Add(numbers[i]);
    }
}

Console.WriteLine($"Tablica: {string.Join(' ', numbers)}");
Console.WriteLine("Powtarzające się liczby:");

foreach (var number in repeated)
{
    var count = 0;
    foreach (var item in numbers)
    {
        if (item == number)
        {
            count++;
        }
    }

    Console.WriteLine($"{number} - {count} razy");
}

Console.WriteLine($"Liczba unikalnych elementów: {distinct.Count}");
Console.WriteLine($"Liczby występujące tylko raz: {string.Join(' ', singleOccurrence)}");
