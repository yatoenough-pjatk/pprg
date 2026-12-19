var numbers = new int[10];

Console.WriteLine("Podaj 10 liczb całkowitych:");
var input = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);

for (var i = 0; i < numbers.Length; i++)
{
    numbers[i] = int.Parse(input[i]);
}

Console.WriteLine($"Tablica przed sortowaniem: {string.Join(' ', numbers)}");

for (var i = 0; i < numbers.Length - 1; i++)
{
    for (var j = 0; j < numbers.Length - i - 1; j++)
    {
        if (numbers[j] > numbers[j + 1])
        {
            var temp = numbers[j];
            numbers[j] = numbers[j + 1];
            numbers[j + 1] = temp;
        }
    }
}

Console.WriteLine($"Tablica po sortowaniu rosnącym: {string.Join(' ', numbers)}");
Array.Reverse(numbers);
Console.WriteLine($"Tablica po sortowaniu malejącym: {string.Join(' ', numbers)}");
