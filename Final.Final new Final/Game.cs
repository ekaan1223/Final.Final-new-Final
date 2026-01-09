using System;
using System.Collections.Generic;
using System.Net.Sockets;

namespace Final
{
    internal class Game
    {
        private readonly string[] stops = { "Hub", "Library", "Lab" };

        private readonly Player player;
        private readonly List<Order> orders = new List<Order>();

        private bool isRunning = true;

        //Random because Shocker battle needs it
        private readonly Random random = new Random();


        private int shockerStepCounter = 0;   /*ne kadar shocker çıkmazsa o kadar shocker çıkma ihtimalini arttırıyor genshindeki pity sistemi*/

        public Game(string playerName)
        {
            player = new Player(playerName);
            SeedOrders(); // ≥5 orders 
        }

        public void Run()
        {
            while (isRunning)
            {
                if (CheckWinLose()) break;

                PrintMenu(); // menu must match :contentReference[oaicite:8]{index=8}
                int choice = ReadIntInRange("Choose: ", 1, 8);

                switch (choice)
                {
                    case 1: ViewOrders(); break;
                    case 2: Travel(); break;
                    case 3: Deliver(); break;
                    case 4: Rest(); break;
                    case 5: Status(); break;
                    case 6: Help(); break;
                    case 7: isRunning = false; break;
                    case 8: Wait();break;
                }

                if (CheckWinLose()) break;
            }
        }

        private void SeedOrders()                   //burada gpt çok yardım etti
        {
            orders.Clear();

            // Id, From, To, Pay, EnergyCost, DeadlineDay
            orders.Add(new Order(1, 0, 1, 35, 2, 5));   // Hub -> Library
            orders.Add(new Order(2, 1, 0, 30, 2, 7));   // Library -> Hub
            orders.Add(new Order(3, 0, 2, 45, 3, 10));  // Hub -> Lab
            orders.Add(new Order(4, 2, 1, 50, 3, 13));  // Lab -> Library
            orders.Add(new Order(5, 1, 2, 55, 4, 18));  // Library -> Lab
            orders.Add(new Order(6, 2, 0, 60, 4, 22));  // Lab -> Hub
        }

        private void PrintMenu()
        {
            Console.WriteLine("\n[1] View Orders");
            Console.WriteLine("[2] Travel");
            Console.WriteLine("[3] Deliver");
            Console.WriteLine("[4] Rest");
            Console.WriteLine("[5] Status");
            Console.WriteLine("[6] Help");
            Console.WriteLine("[7] Quit");
            Console.WriteLine("[8] Wait");
        }

        private void ViewOrders()
        {
            Console.WriteLine("\n--- ORDERS ---");
            foreach (Order o in orders)
                Console.WriteLine(o.ToDisplayString(stops));
            Console.WriteLine("--------------");
        }

        private void Travel()
        {
            Console.WriteLine("\n--- TRAVEL ---");
            Console.WriteLine($"Current location: {stops[player.currentLocation]}");
            Console.WriteLine("Travel costs 10 coins & 1 energy (Day does NOT advance)");

            Console.WriteLine("[1] Hub");
            Console.WriteLine("[2] Library");
            Console.WriteLine("[3] Lab");

            int dest = ReadIntInRange("Where to? ", 1, 3) - 1;

            if (dest == player.currentLocation)
            {
                Console.WriteLine("You are already there.");
                return;
            }

            /*guarding actionlar / ne olur ne olmazlar */
            if (player.Money < 10)
            {
                Console.WriteLine("Not enough money to travel.");
                return;
            }

            if (player.Energy < 1)
            {
                Console.WriteLine("Not enough energy to travel.");
                return;
            }

            player.Money -= 10;
            player.Energy -= 1;
            player.currentLocation = dest;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"You traveled to {stops[player.currentLocation]} (Day is STILL {player.currentDays})");
            Console.ResetColor();

            // Shocker on travel
            TryTriggerShocker("Travel");
        }

        private void Deliver()
        {
            Console.WriteLine("\n--- DELIVER ---");
            Console.WriteLine("You are at: " + stops[player.currentLocation]);

            //Find orders that can be delivered from this location
            List<Order> available = new List<Order>();

            for (int i = 0; i < orders.Count; i++)
            {
                Order currentOrder = orders[i];

                bool notDeliveredYet = (currentOrder.Delivered == false);
                bool sameLocation = (currentOrder.From == player.currentLocation);

                if (notDeliveredYet && sameLocation)
                {
                    available.Add(currentOrder);
                }
            }

            // If no orders stop
            if (available.Count == 0)
            {
                Console.WriteLine("No orders available from this location.");
                return;
            }

            //Show orders
            Console.WriteLine("Orders you can deliver now:");
            for (int i = 0; i < available.Count; i++)
            {
                Order o = available[i];
                Console.Write("[" + (i + 1) + "] ");
                Console.WriteLine(o.ToDisplayString(stops));
            }

            //Pick an order number
            int pick = ReadIntAllowZero("Pick an order number (0 = cancel): ");
            if (pick == 0) return;

            if (pick < 1 || pick > available.Count)
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            //Get chosen order
            int index = pick - 1;
            Order chosen = available[index];

            // 6) Energy check
            if (player.Energy < chosen.EnergyCost)
            {
                Console.WriteLine("Not enough energy to deliver this order.");
                return;
            }

            //Spend energy
            player.Energy = player.Energy - chosen.EnergyCost;

            //Day +1 (deliver advances day)
            player.currentDays = player.currentDays + 1;

            //Move to destination
            player.currentLocation = chosen.To;

            //On-time check
            bool onTime = (player.currentDays <= chosen.DeadlineDay);

            //Pay
            int earnedMoney;
            if (onTime)
            {
                earnedMoney = chosen.Pay;
                player.Reputuation = player.Reputuation + 1; // Rep +1 only if on time
            }
            else
            {
                earnedMoney = chosen.Pay / 2; // half pay if late
            }

            player.Money = player.Money + earnedMoney;

            //Mark delivered
            chosen.Delivered = true;

            //Print result
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Delivered! Now you are at: " + stops[player.currentLocation]);
            Console.ResetColor();

            if (onTime)
                Console.WriteLine("On-time => +" + earnedMoney + " money AND +1 reputation.");
            else
                Console.WriteLine("Late => +" + earnedMoney + " money (half pay) AND no reputation.");

            Console.WriteLine("Day is now " + player.currentDays);

            
            TryTriggerShocker("Delivery");

        }

        private void Rest()
        {
            Console.WriteLine("\n--- REST ---");

            player.currentDays += 1;
            player.Energy += 2;


            if (player.Energy > 5) player.Energy = 5;

            Console.WriteLine($"Rested. Energy: {player.Energy}/5 | Day: {player.currentDays}");
        }

        private void Status()
        {
            Console.WriteLine("\n--- STATUS ---");
            Console.WriteLine($"Day: {player.currentDays}/25");
            Console.WriteLine($"Location: {stops[player.currentLocation]}");
            Console.WriteLine($"Energy: {player.Energy}/5");
            Console.WriteLine($"Money: {player.Money}");
            Console.WriteLine($"Reputation: {player.Reputuation}/4");

            Console.WriteLine($"HP (extra feature): {player.playerHealth}");
            Console.WriteLine($"HENSHIN: {player.HENSHIN}");
            Console.WriteLine("--------------");
        }

        private void Help()
        {
            Console.WriteLine("\n--- HELP ---");
            Console.WriteLine("Goal: Reach Reputation >= 4 by Day 25 without going into debt.");
            Console.WriteLine("Travel: -10 money, -1 energy (day does NOT advance).");
            Console.WriteLine("Deliver: must be at From, spend EnergyCost, Day +1, move to To.");
            Console.WriteLine("On-time: full pay +1 reputation. Late: half pay and no reputation.");
            Console.WriteLine("Rest: +2 energy (cap 5) and Day +1.");
            Console.WriteLine("Lose: Money < 0 anytime OR Day > 25 without meeting win condition.");
            Console.WriteLine("Extra feature: Shocker can trigger after Travel/Delivery.");
            Console.WriteLine("--------------");
        }

        private void Wait()
        {
            Console.WriteLine("You just sat there whole day no blinking no nothing...");
            player.currentDays++;
            Console.WriteLine("Day is now " + (player.currentDays));
            
        }

        //Genshin pity sistemi 3 tanede bir kesin shocker
        private void TryTriggerShocker(string reason)  /*burda işte try trigger shockerın içini doldurma sebebim geliyor 
                                                        * burdaki reason önceki shockerlarda içinde yazan mesela takes out the deliver (turkhis character kullanmak istemedim thats why i wrote that part english)
                                                        * ve bir anda sebebini yazıyor*/
        {

            shockerStepCounter++;

            if (shockerStepCounter >= 3)
            {
                shockerStepCounter = 0;
                Console.WriteLine($"\n(Shocker event triggered after: {reason})");

                Shocker.ShockerEncounter(ref player.playerHealth, player.HENSHIN, ref player.Money, random, ref isRunning);
            }
        }

        private bool CheckWinLose()
        {
            //battle sisteminin needleri
            if (player.playerHealth <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nYou got defeated in battle... GAME OVER.");
                Console.ResetColor();
                isRunning = false;
                return true;
            }

            //Money < 0 
            if (player.Money < 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nYou went into debt... GAME OVER.");
                Console.ResetColor();
                isRunning = false;
                return true;
            }

            if (player.Energy <= 0)
            {
                Console.ForegroundColor= ConsoleColor.Red;
                Console.WriteLine("\n You died from exaustion.... GAME OVER");
                Console.ResetColor();
                isRunning = false;
                return true;
            }

            // Win: Rep ≥ 4, Money ≥ 0, Day ≤ 25 
            if (player.Reputuation >= 4 && player.Money >= 0 && player.currentDays <= 25)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nReputation 4 reached by Day 25 without debt... YOU WIN!");
                Console.ResetColor();
                isRunning = false;
                return true;
            }

            //day passes 25 without winning => game over 
            if (player.currentDays > 25)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nDay > 25... too late. GAME OVER.");
                Console.ResetColor();
                isRunning = false;
                return true;
            }

            return false;
        }


        private int ReadIntInRange(string prompt, int min, int max)            /*defensive input kısımında gpt efendiden yardım aldım*/
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int value) && value >= min && value <= max)
                    return value;

                Console.WriteLine($"Invalid input. Enter a number between {min} and {max}.");
            }
        }

        private int ReadIntAllowZero(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int value) && value >= 0)
                    return value;

                Console.WriteLine("Invalid input. Enter a number (0 is allowed).");
            }
        }
    }
}
