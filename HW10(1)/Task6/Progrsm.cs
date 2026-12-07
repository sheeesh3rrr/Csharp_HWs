using System;

class Program
{
    static void LogDeath(string name)
    {
        Console.WriteLine($"[Лог] Монстр {name} убит");
    }

    static void AddExperience(string name)
    {
        Console.WriteLine($"[Опыт] +50 за {name}");
    }

    static void Main()
    {
        Monster monster = new Monster("Гоблин", 30);

        monster.Died += LogDeath;
        monster.Died += AddExperience;

        monster.TakeDamage(15);
        monster.TakeDamage(20);
    }
}