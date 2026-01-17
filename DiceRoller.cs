using System;

namespace Mission2
{
    // DiceRoller is responsible for rolling dice and counting results
    public class DiceRoller
    {
        //method rolling two six sided dices
        public int[] RollDice(int numberOfRolls)
        {
            //array to hold counts for sums 2-12
            int[] results = new int[13];
            
            //creates a random object to generate random numbers
            Random random = new Random();

            for (int i = 0; i < numberOfRolls; i++)
            {
                int die1 = random.Next(1, 7);
                int die2 = random.Next(1, 7);

                int sum = die1 + die2;
                //increases the sum by one 
                results[sum]++;
            }
            //return the array counting all roll counts
            return results;
        }
    }
}