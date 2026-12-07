using System;

class Program
{
    static void PrintMessage()
    {
        Console.WriteLine("Время вышло!");
    }

    static void Main()
    {
        GameTimer timer = new GameTimer(3);

        timer.TimeUp += PrintMessage;

        timer.Tick();
        timer.Tick();
        timer.Tick();
    }
}