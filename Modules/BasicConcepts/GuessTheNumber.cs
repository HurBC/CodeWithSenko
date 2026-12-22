using System;

namespace CodeWithSenko.Modules.BasicConcepts;

/// <summary>
/// This class contains a more detailed version of the post “Guess the number” uploaded on October 2, 2023.
/// It is our first mini project, and it uses what we saw in the previous lessons:
/// <list type="bullet">
///     <item><description>Print and Read</description></item>
///     <item><description>Data types</description></item>
///     <item><description>Operators</description></item>
///     <item><description>Conditionals (if, else if and else)</description></item>
///     <item><description>Do-while loop</description></item>
/// </list>
/// </summary>
public class GuessTheNumber : Module
{
    protected override void ModuleBody()
    {
        /*------------------*/
        /* Guess the number */
        /*------------------*/

        // So far we have seen each topic separately, so it's time to put them together in our first mini project: a number guessing game.
        // The program thinks of a number, and you have to guess it.
        // Let's get started!!!

        // To begin with, we will create an object of type “Random”.
        // This will allow us to access the methods of the class “Random”.
        Random random = new Random();

        // Once we have created our object, we are going to create 2 variables of type int, “randomNumber” and “value”.
        int randomNumber, value;

        // Now we assign to “randomNumber” the “Next” method of our object, and we give it the parameters 1 and 101.
        // This will allow us to generate a “random” number between 1 and 100.
        // Why 101? Because the first number is included, but the last one is not.
        randomNumber = random.Next(1, 101);

        // [EXTRA]
        // Why did I write “random” with quotation marks?
        // Because computers are very bad at being random, so they use an algorithm that generates numbers that look random.
        // For a game this is perfect, but never use it for passwords or anything related to security.
        // [EXTRA]

        Console.WriteLine("Welcome to Guess the number");
        Console.WriteLine("Choose a number between 1 to 100 please (or press Enter without writing anything to give up)\n");

        // Now we will use a “do-while” loop with a condition that will check if “randomNumber” is not equal to “value”.
        // Do you remember why a do-while? Because we need to ask for the number at least once.
        do
        {
            Console.Write("Your number: ");

            // If we write this, we will get an error, because as we saw before, “ReadLine” returns a value of type string:
            // value = Console.ReadLine();

            // We need to convert our string to an int. For this, we can use the “Parse” method, which transforms strings into numeric values:
            // value = int.Parse(Console.ReadLine());

            // But what happens if the user writes “potato”?
            // The program explodes, because “potato” is not a number (I hope).

            String? answer = Console.ReadLine();

            if (String.IsNullOrWhiteSpace(answer))
            {
                Console.WriteLine($"You gave up :( The number was: {randomNumber}");

                // “return” ends the method, so the game ends here
                return;
            }

            // So we use “TryParse”, which tries to convert the string, and returns true or false depending on whether it was able to do it.
            // The converted number is saved in the variable that we write after “out”.
            if (!int.TryParse(answer, out value))
            {
                // When it fails, TryParse leaves a 0 in “value”, and since our number is never 0, the loop continues
                Console.WriteLine("That's not a number, stop trying to break my game\n");
            }
            else if (value < randomNumber)
            {
                Console.WriteLine("The number is larger than: " + value + "\n");
            }
            else if (value > randomNumber)
            {
                Console.WriteLine("The number is smaller than: " + value + "\n");
            }
        } while (randomNumber != value);

        // If we get here, it's because the user guessed the number, so we let them know that their answer is correct.
        Console.WriteLine("\nYou are right!!");
        Console.WriteLine("The number was: " + value);

        // [EXTRA]
        // Do you want to always win in 7 attempts or less?
        // Start with 50, and then always choose the number in the middle of the ones that are left.
        // Each attempt removes half of the numbers: 100 -> 50 -> 25 -> 12 -> 6 -> 3 -> 1
        // Congratulations, you have just learned an algorithm called binary search.
        // [EXTRA]

        // Now it's your turn, my dear reader.
        // Try to add an attempt counter, or a limit of attempts so the user can lose.
    }

    public GuessTheNumber()
    {
        ModuleName("Guess The Number");
        IsSubModule(true);
    }
}
