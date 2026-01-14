//Sabrina Wong section 1

namespace Mission2
{

    internal class Program
    {
        private static void Main(string[] args)
        {
            //Welcome message
            Console.WriteLine("Welcome to the dice throwing simulator!");
            Console.WriteLine("How many dice rolls would you like to simulate?");

            // Read the user input and convert it into an integer
            int numRolls = int.Parse(Console.ReadLine());

            //instance of diceroller class
            DiceRoller roller = new DiceRoller();

            // call the rolldice method and store the results in an array
            int[] results = roller.RollDice(numRolls);

            Console.WriteLine();
            Console.WriteLine("DICE ROLLING SIMULATION RESULTS");
            Console.WriteLine("Each \"*\" represents 1% of the total number of rolls.");
            Console.WriteLine($"Total number of rolls = {numRolls}.");
            Console.WriteLine();

            //loop through all possible dice sums
            for (int i = 2; i <= 12; i++)
            {
                int percentage = 100 * results[i] / numRolls;
                Console.Write(i + ": ");
                Console.WriteLine(new string('*', percentage));
            }

            //Goodbye message
            Console.WriteLine();
            Console.WriteLine("Thank you for using the dice throwing simulator. Goodbye!");
            Console.WriteLine();
        }
    }
}