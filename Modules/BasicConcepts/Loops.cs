using System;

namespace CodeWithSenko.Modules.BasicConcepts;

/// <summary>
/// This class contains a more detailed version of the posts:
/// <list type="table">
///     <item>
///         <term>Loops part 1</term>
///         <description>September 26, 2023</description>
///     </item>
///     <item>
///         <term>Loops part 2</term>
///         <description>September 28, 2023</description>
///     </item>
/// </list>
/// </summary>
/// <remarks>
/// <strong>Topics covered:</strong>
/// <list type="bullet">
///     <item><description>for and foreach.</description></item>
///     <item><description>while and do-while.</description></item>
///     <item><description>Infinite loops.</description></item>
///     <item><description>break and continue.</description></item>
/// </list>
/// </remarks>
public class Loops : Module
{
    protected override void ModuleBody()
    {
        /*-------*/
        /* Loops */
        /*-------*/

        // What is a loop?
        // Imagine you want to print the numbers from 0 to 9. You could write ten Console.WriteLine, one for each number.
        // It works, but what if I now ask you to go up to 1000?
        // You are not going to write a thousand lines (I hope), and that's what loops are for.

        // Loops are structures that repeat a block of code as long as a condition is met.
        // You will find them in almost any programming language, and in C# there are four types:
        // - for
        // - foreach
        // - while
        // - do-while

        /*-----*/
        /* for */
        /*-----*/

        // This loop is used when we know how many times the code should be repeated.
        // It is made up of an initial variable, a condition, and an increment or decrement of the variable.

        // Let's look at a basic example
        for (int i = 0; i < 10; i++)
        {
            Console.Write(i);
        }

        Console.Write('\n');

        // In this case our program will print the numbers from 0 to 9, since the moment our variable “i” reaches 10, the condition is no longer met and our loop ends.

        // And what if I want to go backwards?
        // Then we use a decrement
        for (int i = 9; i >= 0; i--)
        {
            Console.Write(i);
        }

        Console.Write('\n');

        /*---------*/
        /* foreach */
        /*---------*/

        // Unlike the “for” loop, the “foreach” loop is responsible for traversing collection-type objects such as: lists, arrays, strings, sets, queues and stacks.
        // Like the “for” loop, this loop has an initial variable, but instead of incrementing or decrementing, it will take the value of each element in the collection.

        String txt = "Senko San Supremacy";

        foreach (var i in txt)
        {
            Console.Write(i);
        }

        Console.Write('\n');

        // Our program in this case will print each character in the string (remember that a string is a list of characters).
        // It will look the same as in the variable declaration since we are using the “Write” method, but if we use the “WriteLine” method it will print the string vertically.

        /*-------*/
        /* while */
        /*-------*/

        // Earlier we saw the “for” and “foreach” loops, but what about the other two loops?
        // The “while” loop will repeat as many times as necessary until its condition is no longer met.
        // Unlike the “for” loop, this loop only has a condition inside its parentheses.

        int x = 0;

        while (x < 10)
        {
            Console.Write(x);

            x++;
        }

        Console.Write('\n');

        // As you can see, its syntax is somewhat simpler than that of a “for” loop,
        // but the variable to be compared must be incremented inside the loop, otherwise the loop will repeat forever.

        /* Ways to make an infinite loop */
        // (If you try these, press Ctrl + C to stop the program)

        // Not incrementing the variable
        // int y = 0;
        // Console.WriteLine("What is the best programming language?");
        // Thread.Sleep(2000); // Waits 2 seconds, for the drama
        // while (y < 10)
        // {
        //     Console.Write("C#");
        // }

        // Using the wrong operator
        // while (y < 10)
        // {
        //     Console.Write("C#");
        //     y--;
        // }

        // [EXTRA]
        // Is the last one really infinite? The truth is, no.
        // The smallest number that an int can store is -2,147,483,648 (we saw this in the DataTypes lesson).
        // And what happens if we subtract 1 from it? It goes around to the other end, and becomes 2,147,483,647. This is called overflow.
        // That number is not less than 10, so the loop ends... after printing “C#” more than two billion times.
        // [EXTRA]

        // Declaring the condition as “true”
        // while (true)
        // {
        //     Console.Write("C#");
        // }

        /*----------*/
        /* do-while */
        /*----------*/

        // Unlike the “while” loop, the “do-while” loop executes the code block before checking if the condition is true.
        // Its syntax consists of the keyword “do” followed by the braces “{}”, the code block, and at the end the while statement.

        int z = 0;

        do
        {
            Console.Write(z);

            z++;
        } while (z < 10);

        Console.Write('\n');

        // You may think that both loops are the same, and if we execute the previous “while” loop and this one, both will execute the same number of times.
        // So why would I want to use a do-while loop?

        // The difference appears when the condition is false from the beginning.
        // Let's look at an example:

        int a = 5, b = 5;

        while (a < 5)
        {
            Console.WriteLine("The value of a is: " + a);

            a++;
        }

        do
        {
            Console.WriteLine("The value of b is: " + b);

            b++;
        } while (b < 5);

        // If we run the above code, we can see that only the code block of the “do-while” loop was executed, unlike the “while” loop, which was not executed.
        // This is very useful when you need to do something at least once, like asking the user for a number.
        // We will use it in the Guess The Number lesson.

        /*--------------------*/
        /* break and continue */
        /*--------------------*/

        // And what if I want to stop a loop before it ends?
        // For that we have two reserved words:
        // - break: ends the loop (yes, the same one from the switch)
        // - continue: skips the rest of the code of this repetition and goes to the next one

        for (int i = 0; i < 10; i++)
        {
            // Skip the 3
            if (i == 3) continue;

            // End the loop at 6
            if (i == 6) break;

            Console.Write(i);
        }

        Console.Write('\n');

        // Before running it, what do you think it will print?
    }

    public Loops()
    {
        ModuleName("Loops");
        IsSubModule(true);
    }
}
