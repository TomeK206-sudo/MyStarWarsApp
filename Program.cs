using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace MyStarWarsApp;

class Program
{
    // Force alignment
    public static string alignment = "";

    // Player state
    public static int health = 100;
    public static int forcePower = 100;

    // Enemy state
    public static int enemyHealth = 85;
    public static string sithEnemy = "Sith Acolyte";
    public static string jediEnemy = "Imperial Trooper";

    static readonly Random rng = new Random();

    // Combat system for Dark Side
    static void DarkCombat()
    {
        bool enemyStunned = false;

        while (health > 0 && enemyHealth > 0)
        {
            Console.Clear();
            DrawHud();

            Console.WriteLine("Choose your ability:");
            Console.WriteLine(" 1) Force Lightning  (-20 FP)  [18–28 dmg, 20% stun]");
            Console.WriteLine(" 2) Force Choke      (-10 FP)  [10–16 dmg]");
            Console.WriteLine(" 3) Basic Attack      (0 FP)   [6–12 dmg]");
            Console.WriteLine(" 4) Recharge          (+15 FP)");
            Console.Write("> ");

            string choice = Console.ReadLine()?.Trim() ?? "";

            // ----- Player turn -----
            switch (choice)
            {
                case "1":
                    if (forcePower < 20) { NotEnoughForce(20); Pause(); continue; }
                    forcePower -= 20;
                    int lDmg = rng.Next(18, 29);
                    enemyHealth = Math.Max(0, enemyHealth - lDmg);
                    Console.WriteLine($"\n⚡ You unleash Force Lightning for {lDmg} damage!");
                    enemyStunned = rng.Next(100) < 20; // 20% stun
                    if (enemyStunned) Console.WriteLine($"🌀 {sithEnemy} is stunned and will miss their turn!");
                    break;

                case "2":
                    if (forcePower < 10) { NotEnoughForce(10); Pause(); continue; }
                    forcePower -= 10;
                    int cDmg = rng.Next(10, 17);
                    enemyHealth = Math.Max(0, enemyHealth - cDmg);
                    Console.WriteLine($"\n🫳 You use Force Choke for {cDmg} damage!");
                    break;

                case "3":
                    int bDmg = rng.Next(6, 13);
                    enemyHealth = Math.Max(0, enemyHealth - bDmg);
                    Console.WriteLine($"\n🗡️  You strike for {bDmg} damage!");
                    break;

                case "4":
                    int before = forcePower;
                    forcePower = Math.Min(100, forcePower + 15);
                    Console.WriteLine($"\n🧘 You focus and regain {forcePower - before} Force Power.");
                    break;

                default:
                    Console.WriteLine("\nInvalid choice. You hesitate...");
                    break;
            }

            if (enemyHealth <= 0) break;

            // ----- Enemy turn -----
            if (!enemyStunned)
            {
                int eDmg = rng.Next(8, 15); // 8–14
                health = Math.Max(0, health - eDmg);
                Console.WriteLine($"\n{sithEnemy} attacks and deals {eDmg} damage!");
            }
            else
            {
                enemyStunned = false; // stun wears off after skipping one turn
            }

            Pause();
        }

        Console.WriteLine();
        if (health > 0) Console.WriteLine($"🎉 You defeated the {sithEnemy}!");
        else Console.WriteLine($"💀 You were defeated by the {sithEnemy}…");
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
    }

    // Combat system for Light Side
    static void LightCombat()
    {
        bool enemyStunned = false;

        while (health > 0 && enemyHealth > 0)
        {
            Console.Clear();
            DrawHud();

            Console.WriteLine("Choose your ability:");
            Console.WriteLine(" 1) Force Judgement  (-20 FP)  [18–28 dmg, 20% stun]");
            Console.WriteLine(" 2) Force Slam      (-10 FP)  [10–16 dmg]");
            Console.WriteLine(" 3) Basic Attack      (0 FP)   [6–12 dmg]");
            Console.WriteLine(" 4) Meditation          (+15 FP)");
            Console.Write("> ");

            string choice = Console.ReadLine()?.Trim() ?? "";

            // ----- Player turn -----
            switch (choice)
            {
                case "1":
                    if (forcePower < 20) { NotEnoughForce(20); Pause(); continue; }
                    forcePower -= 20;
                    int lDmg = rng.Next(18, 29);
                    enemyHealth = Math.Max(0, enemyHealth - lDmg);
                    Console.WriteLine($"\n⚡ You unleash Force Judgement for {lDmg} damage!");
                    enemyStunned = rng.Next(100) < 20; // 20% stun
                    if (enemyStunned) Console.WriteLine($"🌀 {jediEnemy} is stunned and will miss their turn!");
                    break;

                case "2":
                    if (forcePower < 10) { NotEnoughForce(10); Pause(); continue; }
                    forcePower -= 10;
                    int cDmg = rng.Next(10, 17);
                    enemyHealth = Math.Max(0, enemyHealth - cDmg);
                    Console.WriteLine($"\n🫳 You use Force Slam for {cDmg} damage!");
                    break;

                case "3":
                    int bDmg = rng.Next(6, 13);
                    enemyHealth = Math.Max(0, enemyHealth - bDmg);
                    Console.WriteLine($"\n🗡️  You strike for {bDmg} damage!");
                    break;

                case "4":
                    int before = forcePower;
                    forcePower = Math.Min(100, forcePower + 15);
                    Console.WriteLine($"\n🧘 You meditate and regain {forcePower - before} Force Power.");
                    break;

                default:
                    Console.WriteLine("\nInvalid choice. You hesitate...");
                    break;
            }

            if (enemyHealth <= 0) break;

            // ----- Enemy turn -----
            if (!enemyStunned)
            {
                int eDmg = rng.Next(8, 15); // 8–14
                health = Math.Max(0, health - eDmg);
                Console.WriteLine($"\n{jediEnemy} attacks and deals {eDmg} damage!");
            }
            else
            {
                enemyStunned = false; // stun wears off after skipping one turn
            }

            Pause();
        }

        Console.WriteLine();
        if (health > 0) Console.WriteLine($"🎉 You defeated the {jediEnemy}!");
        else Console.WriteLine($"💀 You were defeated by the {jediEnemy}…");
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
    }

    static void DrawHud()
    {
        Console.WriteLine($"Player HP: {health}/100   FP: {forcePower}/100");

        if (alignment == "light side")
        {
            Console.WriteLine($"{jediEnemy} HP: {enemyHealth}/85");
            Console.WriteLine(new string('-', 34));
        }
        else
        {
            Console.WriteLine($"{sithEnemy} HP: {enemyHealth}/85");
            Console.WriteLine(new string('-', 34));
        }
    }

    static void NotEnoughForce(int needed)
    {
        Console.WriteLine($"❌ Not enough Force Power (need {needed}). Choose Basic Attack or Recharge.");
    }

    static void Pause()
    {
        Console.WriteLine("\n(Press any key for next turn...)");
        Console.ReadKey(true);
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Hello, young one!");
        Console.WriteLine("Choose your force alignment: Light Side or Dark Side?");
        alignment = Console.ReadLine()?.Trim().ToLower() ?? "";

        while (alignment != "light side" && alignment != "dark side")
        {
            Console.WriteLine("Invalid choice. Please choose 'Light Side' or 'Dark Side'.");
            alignment = Console.ReadLine()?.Trim().ToLower() ?? "";
        }

        if (alignment == "light side")
        {
            Console.Clear();
            Console.WriteLine("You have chosen the path of the Jedi. May the Force be with you!");
            Console.WriteLine("Press any key to face your enemy...");
            Console.ReadKey(true);
            LightCombat();
        }
        else
        {
            Console.Clear();
            Console.WriteLine("You have embraced the Dark Side. Power and ambition will guide you!");
            Console.WriteLine("Press any key to face your enemy...");
            Console.ReadKey(true);
            DarkCombat();
        }
    }
}
