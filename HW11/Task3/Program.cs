namespace Task3;

internal class Program
{
    static void Main()
    {
        MyList<int> numbers = new MyList<int>();

        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);
        numbers.Add(40);
        numbers.Add(50);

        Console.WriteLine($"Количество элементов: {numbers.Size}");
        Console.WriteLine($"Размер буфера: {numbers.Capacity}");

        numbers[2] = 35;
        numbers.Erase(1);

        Console.WriteLine("После изменения и удаления:");
        for (int i = 0; i < numbers.Size; i++)
            Console.WriteLine(numbers[i]);

        numbers.Capacity = numbers.Size;
        Console.WriteLine($"Размер буфера после уменьшения: {numbers.Capacity}");

        MyList<string> items = new MyList<string>(1);
        items.Add("Меч");
        items.Add("Щит");

        Console.WriteLine("Список предметов:");
        for (int i = 0; i < items.Size; i++)
            Console.WriteLine(items[i]);
    }
}
