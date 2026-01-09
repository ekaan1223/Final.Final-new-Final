using System;

namespace Final
{
    internal static class Shocker
    {
        public static void ShockerEncounter(             /*tamamıyla benim kodum shocker kısmı*/
            ref int playerHealth,
            bool HENSHIN,
            ref int money,
            Random random,
            ref bool isRunning)
        {
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine("\n EEEEEEEE");
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine("\n!!! SHOCKER ATTACK !!!");
            Console.ResetColor();

            int shockerHp = random.Next(30, 51);

            while (true)
            {
                if (playerHealth <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("You were defeated... GAME OVER.");
                    Console.ResetColor();
                    isRunning = false;
                    return;
                }

                Console.WriteLine($"\nYour HP: {playerHealth} | Shocker HP: {shockerHp}");

                if (HENSHIN)
                {
                    Console.WriteLine("[1] Rider Punch");
                    Console.WriteLine("[2] Rider Kick");
                    Console.WriteLine("[3] Escape");
                }
                else
                {
                    Console.WriteLine("You can't fight back.");
                    Console.WriteLine("[1] Escape");
                }

                Console.Write("Choose: ");
                string choice = Console.ReadLine();

                /*RIDDEEEEEER PUNCH*/
                if (HENSHIN && choice == "1")
                {
                    int playerDmg = random.Next(12, 21); // 12-20
                    shockerHp -= playerDmg;

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"RIDER PUNCH! You deal {playerDmg} damage!");
                    Console.ResetColor();

                    if (shockerHp <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("You defeated the Shocker soldier!");
                        Console.ResetColor();

                        money += 25;
                        Console.WriteLine("+25 Money");
                        return;
                    }

                    int shockerDmg = random.Next(6, 13); // 6-12
                    playerHealth -= shockerDmg;

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Shocker strikes back! You take {shockerDmg} damage!");
                    Console.ResetColor();

                    continue;
                }

                /*RIDERRRR KIIICK*/
                if (HENSHIN && choice == "2")
                {
                    int playerDmg = random.Next(20, 31);
                    shockerHp -= playerDmg;
                    money -= 15; //balance is balance amirite

                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine($"RIDER KICK!! You deal {playerDmg} damage!");
                    Console.WriteLine($"While you were jumping you dropped 15 dollars your money is now {money}");
                    Console.ResetColor();

                    if (shockerHp <= 0)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("You defeated the Shocker soldier!");
                        Console.ResetColor();

                        money += 25;
                        Console.WriteLine("+25 Money");
                        return;
                    }

                    int shockerDmg = random.Next(6, 13);
                    playerHealth -= shockerDmg;

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Shocker strikes back! You take {shockerDmg} damage!");
                    Console.ResetColor();

                    continue;
                }


                if ((!HENSHIN && choice == "1") || (HENSHIN && choice == "3"))
                {
                    int escapeChancePercent = 35;
                    int roll = random.Next(0, 50);
                    bool escaped = roll < escapeChancePercent;

                    if (escaped)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("You escaped successfully!");
                        Console.ResetColor();
                        return;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Escape failed!");
                        Console.ResetColor();

                        int shockerDmg = random.Next(6, 13);
                        playerHealth -= shockerDmg;
                        Console.WriteLine($"Shocker punishes you for trying to run. You take {shockerDmg} damage!");
                        continue;
                    }
                }

                Console.WriteLine("Invalid choice.");
            }
        }
    }
}
