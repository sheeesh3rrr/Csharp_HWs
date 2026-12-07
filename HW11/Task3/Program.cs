using System;

MyList<int> numbers = new();

for (int i = 1; i <= 5; i++)
    numbers.Add(i * 10);

Console.WriteLine($"Size: {numbers.Size}");
Console.WriteLine($"Capacity: {numbers.Capacity}");

numbers.Erase(1);
numbers[0] = 100;

Console.WriteLine("После удаления и замены:");
for (int i = 0; i < numbers.Size; i++)
    Console.WriteLine(numbers[i]);

numbers.Capacity = 4;
Console.WriteLine($"Size: {numbers.Size}");
Console.WriteLine($"Capacity: {numbers.Capacity}");

MyList<string> words = new(2);
words.Add("Меч");
words.Add("Лук");
words.Add("Посох");
Console.WriteLine(words[2]);
