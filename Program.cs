// See https://aka.ms/new-console-template for more information
using Mission2;

internal class Program
{
    public static void Main(string[] args)
    {
        DiceRoll dr = new DiceRoll();

        System.Console.WriteLine("Welcome to the dice throwing simulator!");

        System.Console.WriteLine("How many dice rolls would you like to simulate?: ");

        string input = Console.ReadLine();

        int rolls = int.Parse(input);

        int[] results = dr.SimulateRolls(rolls);

        System.Console.WriteLine("DICE ROLLING SIMULATION RESULTS ");
        System.Console.WriteLine("Each '*' represents 1% of the total number of rolls. ");
        System.Console.WriteLine("Total number of rolls = " + rolls);

        for (int sum = 2; sum <= 12; sum++)
        {
            int count = results[sum - 2];
            double percent = (double)count / rolls * 100;
            int stars = (int)Math.Round(percent);
            
            Console.Write(sum + ": "); 
            for (int i = 0; i < stars; i++)
            {
                Console.Write("*");
            }
            Console.WriteLine();
        }
        
        System.Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
    }

}

