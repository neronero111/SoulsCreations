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

            int playerHealth = 100, maxHealth = 100, gold = 10, enemyDamage = 1, posX = 2, posY = 1;
            // карта
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("#####");
            Console.WriteLine("#####");
            Console.WriteLine("#####");
            Console.ResetColor();
            // позиция игрока
            Console.SetCursorPosition(posX, posY);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("+");
            Console.ResetColor();
            Console.SetCursorPosition(0, 3);
            // состояние героя
            Console.WriteLine($"❤︎⁠ {playerHealth}/{maxHealth} 🪙{gold,-5}");
            // урон от противника
            Console.Write("Введите урон противника: ");
            int.TryParse(Console.ReadLine(), out enemyDamage);
            playerHealth -= enemyDamage;
            if (playerHealth <= 0)
            {
                playerHealth = 0;
            }
            Console.SetCursorPosition(0, 3);
            Console.WriteLine($"❤︎⁠ {playerHealth}/{maxHealth} 🪙{gold,-5}");
            //движение в одно направление
            Console.Write("Введите направление движения: ");
            var key = Console.ReadKey();
            if (key.Key == ConsoleKey.W)
            {
                Console.SetCursorPosition(posX, posY);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("#");
                Console.ResetColor();
                posY -= 1;
                Console.SetCursorPosition(posX, posY);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("+");
                Console.ResetColor();
                Console.SetCursorPosition(0, 5);

            }
            if (key.Key == ConsoleKey.A)
            {
                Console.SetCursorPosition(posX, posY);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("#");
                Console.ResetColor();
                posX -= 1;
                Console.SetCursorPosition(posX, posY);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("+");
                Console.ResetColor();
                Console.SetCursorPosition(0, 5);

            }
            if (key.Key == ConsoleKey.S)
            {
                Console.SetCursorPosition(posX, posY);
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("#");
                Console.ResetColor();
                posY += 1;
                Console.SetCursorPosition(posX, posY);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write("+");
                Console.ResetColor();
                Console.SetCursorPosition(0, 5);

            }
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
