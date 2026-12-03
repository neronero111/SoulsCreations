using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoulsCreations
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.OutputEncoding = Encoding.Unicode;

            int playerHealth = 100, maxHealth = 100, gold = 10, enemyDamage = 1, posX = 2, posY = 2;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("#####");
            Console.WriteLine("#####");
            Console.WriteLine("#####");
            Console.ResetColor();

            Console.SetCursorPosition(posX, posY);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("+");
            Console.ResetColor();
            Console.SetCursorPosition(0, 3);

            Console.WriteLine($"❤︎⁠ {playerHealth}/{maxHealth} 🪙{gold,-5}");
            Console.Write("Введите урон противника: ");
            int.TryParse(Console.ReadLine(), out enemyDamage);
            playerHealth -= enemyDamage;
            if (playerHealth <= 0)
            {
                playerHealth = 0;
            }
            Console.SetCursorPosition(0, 3);
            Console.WriteLine($"❤︎⁠ {playerHealth}/{maxHealth} 🪙{gold,-5}");

            Console.Write("Введите направление движения: ");
            var key = Console.ReadKey();
            if (key.Key == ConsoleKey.D)
            {
                Console.SetCursorPosition(posX, posY);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("#");
                Console.ResetColor();
                posX += 1;
                Console.SetCursorPosition(posX, posY);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("+");
                Console.ResetColor();
                Console.SetCursorPosition(0, 5);

            }





        }
    }
}
