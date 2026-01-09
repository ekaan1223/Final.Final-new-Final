using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace Final
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Yakuza Sub Plot Simulator";
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=========================================");
            Console.WriteLine("Welcome to the Yakuza Sub Plot Simulator!");
            Console.WriteLine("=========================================");
            Console.WriteLine("Please go ahead and pick your name:");
            Console.ResetColor();

            string playerName = Console.ReadLine();

            Console.Write("Welcome ");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write(playerName);
            Console.ResetColor();
            Console.WriteLine(" I hope you have fun");

            // Start game
            Game game = new Game(playerName);
            game.Run();

            Console.WriteLine("\nThanks for playing.");
        }
    }
}
