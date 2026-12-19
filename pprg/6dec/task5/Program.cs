const int size = 4;
var matrix = new int[size, size];
var evenCount = 0;
var oddCount = 0;
var sum = 0;

Console.WriteLine("Podaj 16 liczb całkowitych, wierszami:");

for (var row = 0; row < size; row++)
{
    var input = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);

    for (var column = 0; column < size; column++)
    {
        var number = int.Parse(input[column]);
        matrix[row, column] = number;
        sum += number;

        if (number % 2 == 0)
        {
            evenCount++;
        }
        else
        {
            oddCount++;
        }
    }
}

var max = matrix[0, 0];
Console.WriteLine("\nTablica:");

for (var row = 0; row < size; row++)
{
    var rowSum = 0;
    for (var column = 0; column < size; column++)
    {
        Console.Write($"{matrix[row, column],3}");
        rowSum += matrix[row, column];

        if (matrix[row, column] > max)
        {
            max = matrix[row, column];
        }
    }

    Console.WriteLine($"   Suma wiersza {row + 1}: {rowSum}");
}

Console.WriteLine($"\nSuma wszystkich elementów: {sum}");

for (var column = 0; column < size; column++)
{
    var columnSum = 0;
    for (var row = 0; row < size; row++)
    {
        columnSum += matrix[row, column];
    }

    Console.WriteLine($"Suma kolumny {column + 1}: {columnSum}");
}

Console.WriteLine($"Największy element: {max}");
Console.WriteLine($"Liczby parzyste: {evenCount}");
Console.WriteLine($"Liczby nieparzyste: {oddCount}");
