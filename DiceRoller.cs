using System;
using System.Collections.Generic;
using System.Text;

namespace Mission2
{
    //diceroller class handles the logic for rolling dice
    internal class DiceRoller
    {
        public int[] RollDice(int numRolls)
        {
       
            int[] results = new int[13];
            Random rand = new Random();

            //loop for the number of rolls requested
            for (int i = 0; i < numRolls; i++)
            {
                int die1 = rand.Next(1, 7);
                int die2 = rand.Next(1,7);

                int sum = die1 + die2;
                results[sum]++;

            }

            return results;
            
        }
    }
}
