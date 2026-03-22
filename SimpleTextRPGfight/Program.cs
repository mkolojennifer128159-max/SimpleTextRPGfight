using System;

class RPG
{
    static void Main()
    {
        int playerHP = 100, enemyHP = 80;
        var rand = new Random();

        while (playerHP > 0 && enemyHP > 0)
        {
            int pHit = rand.Next(5, 15);
            int eHit = rand.Next(5, 12);

            enemyHP -= pHit;
            playerHP -= eHit;

            Console.WriteLine($"You hit: {pHit}, Enemy HP: {enemyHP}");
            Console.WriteLine($"Enemy hits: {eHit}, Your HP: {playerHP}\n");
        }

        Console.WriteLine(playerHP > 0 ? "🏆 Victory!" : "💀 Defeat!");
    }
}
