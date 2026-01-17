// George Martinez
// Mission 2 Assignment

using System;

namespace Mission2
{
    // entry point 
    class Program
    {
        static void Main(string[] args)
        {
            //display a welcome message and asks the user how many rolls they want
            Console.WriteLine("Welcome to the dice throwing simulator!");
            Console.Write("How many dice rolls would you like to simulate? ");
            
            //read user input and convert it to a string
            int numberOfRolls = int.Parse(Console.ReadLine()); 
            
            //create an instance of the DiceRoller class
            DiceRoller roller = new DiceRoller();
            //calls the RollDice method
            int [] results = roller.RollDice(numberOfRolls);
            
            Console.WriteLine();
            Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls." );
            Console.WriteLine($"Total number of rolls = {numberOfRolls}.");
            Console.WriteLine();
            
            //loop through all possible sums
            for (int sum = 2; sum <= 12; sum++)
            {
                //calculate the percentage for the sum
                double percentage = (double)results[sum] / numberOfRolls * 100; 
                //round to the nearest whole number to represent a star
                int stars = (int)Math.Round(percentage);

                Console.WriteLine($"{sum}: ");
                Console.WriteLine(new string('*', stars));
            }
            
            Console.WriteLine();
            Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
        }
    }
}