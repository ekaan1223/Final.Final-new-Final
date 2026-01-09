using System;

namespace Final
{
    internal class Player
    {

        public int playerHealth = 50; // extra feature core
        public int currentDays = 1;
        public int Reputuation = 0;
        public int Energy = 5;  // cap 5
        public int Money = 80;

        public int currentLocation = 0; // 0=Hub, 1=Library, 2=Lab

        // Extra feature flag
        public bool HENSHIN = false;

        public Player(string playerName)                 /* ekstra feature olarak tojima wants to be kamen rider referansı 
                                                          * olmasına karar verdim öneririm hocam*/
        {
            if (playerName == "Tojima")  /*tojima bir türlü lowercase sensitive olmuyordu bende o yüzden böyle bıraktım*/
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.BackgroundColor = ConsoleColor.Black;
                Console.WriteLine("You have the HEART AND SOUL of the first kamen rider because of that your strenght is boosted greatly");
                Console.WriteLine("Your very essence of soul and heart combined with your passion set console on fire");
                Console.WriteLine("But for now you will revert back untill you fight shocker");
                Console.ResetColor();

                HENSHIN = true;
            }
        }
    }
}
