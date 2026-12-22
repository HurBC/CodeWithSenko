using System;

namespace CodeWithSenko.Modules.BasicConcepts;

/// <summary>
/// This class contains a more detailed version of the posts:
/// <list type="table">
///     <item>
///         <term>Operators &amp;&amp; Conditionals part 1 (only the conditionals)</term>
///         <description>September 19, 2023</description>
///     </item>
///     <item>
///         <term>Conditionals part 2</term>
///         <description>September 22, 2023</description>
///     </item>
/// </list>
/// </summary>
/// <remarks>
/// <strong>Topics covered:</strong>
/// <list type="bullet">
///     <item><description>if, else and else if.</description></item>
///     <item><description>Ternary operator.</description></item>
///     <item><description>Nested and single line conditionals.</description></item>
///     <item><description>Switch.</description></item>
/// </list>
/// </remarks>
public class Conditionals : Module
{
    protected override void ModuleBody()
    {
        /*--------------*/
        /* Conditionals */
        /*--------------*/

        // What is a conditional?
        // Conditionals are like the decisions a computer makes.
        // It's like when you decide whether to carry an umbrella if it's raining.

        // There are 5 types of conditionals in C#:
        // - if
        // - else if
        // - else
        // - Ternary
        // - Switch

        /*----*/
        /* if */
        /*----*/

        // To declare an “if” conditional, we use the reserved word “if” with the condition inside parentheses.
        // This condition must always be a boolean, so here we can use everything we saw in the Operators lesson.
        // If the condition is met, all the code within it will be executed.

        // Change this value and see what happens
        int gfAge = 18;

        if (gfAge < 18)
        {
            Console.WriteLine("Bro call the FBI NOW");
        }

        // If you run this code, you will see that nothing is printed.
        // Why does this happen?
        // Well, 18 is not less than 18, so the condition is false and C# simply skips that code.

        /*------*/
        /* else */
        /*------*/

        // But what if I want to do something when the condition is NOT met?
        // That's what “else” is for.
        // It must always belong to an “if” or an “else if”, it can't live alone (poor thing).

        // Let's use the previous example, but now with an else
        if (gfAge < 18)
        {
            Console.WriteLine("Bro call the FBI NOW");
        }
        else
        {
            Console.WriteLine("Bro that's not a woman 💀");
        }

        /*---------*/
        /* else if */
        /*---------*/

        // And what if I have more than two options?
        // For that we have “else if”. Like the “else”, it must come after an “if”, and like an “if”, it has its own condition.
        // The code within it will be executed if the previous conditions are not met and its own condition is.

        // Let's use a new example
        // Change this value to “no” or to anything else
        String hasProgrammedInCSharp = "yes";

        if (hasProgrammedInCSharp == "yes")
        {
            Console.WriteLine("I'm glad, I hope you can learn more with me");
        }
        else if (hasProgrammedInCSharp == "no")
        {
            Console.WriteLine("Don't worry, I hope you can learn a lot from me.");
        }
        else
        {
            Console.WriteLine("ANSWER ME!!!! It's a yes or no question");
        }

        // This example checks if the user has programmed in C#.
        // If the answer is “yes”, it executes the “if” code. If the answer is “no”, it executes the “else if” code.
        // Otherwise, the final “else” code is executed.

        // [IMPORTANT] C# checks the conditions from top to bottom and only executes the first one that is met.
        // So the order matters. Look at this:
        int senkoAge = 800;

        if (senkoAge > 18)
        {
            Console.WriteLine("Senko is an adult");
        }
        else if (senkoAge > 500)
        {
            // This will never be printed, because any number greater than 500 is also greater than 18
            Console.WriteLine("Senko is a very old kitsune");
        }
        // How would you fix it?
        // [END OF IMPORTANT]

        /*-----------------------*/
        /* Ternary operator (?:) */
        /*-----------------------*/

        // The ternary operator quickly returns a value based on a condition.
        // Its syntax is the following:
        // condition ? value if the condition is true : value if the condition is false

        String txt = (gfAge < 18) ? "Bro call the FBI NOW" : "Bro that's not a woman 💀";

        Console.WriteLine(txt);

        // In this case, the value of the txt variable will be "Bro that's not a woman 💀", since gfAge is not less than 18.

        /*---------------------*/
        /* Nested conditionals */
        /*---------------------*/

        // Conditionals can contain more conditionals within themselves.
        // This is known as nesting of conditionals and allows us to handle multiple cases.

        if (gfAge >= 18)
        {
            if (gfAge < 80)
            {
                Console.WriteLine("Your girlfriend is cute Bro, what's her Instagram?");
            }
            else
            {
                Console.WriteLine("Your girlfriend looks like my grandmother....wait a minute 💀");
            }
        }
        else
        {
            Console.WriteLine("Bro call the FBI NOW");
        }

        // This works, but it takes up too much space, so we are going to reduce it.

        /*--------------------------*/
        /* Single line conditionals */
        /*--------------------------*/

        // When there is only one instruction inside a conditional, we can remove the curly brackets “{}”.
        // Let's see this with the above code:

        if (gfAge >= 18)
        {
            if (gfAge < 80)
                Console.WriteLine("Your girlfriend is cute Bro, what's her Instagram?");
            else
                Console.WriteLine("Your girlfriend looks like my grandmother....wait a minute 💀");
        }
        else Console.WriteLine("Bro call the FBI NOW");

        // But be careful with this!!!
        // Without curly brackets, only the first instruction belongs to the conditional, no matter how pretty your indentation is.
        // For example:
        // if (gfAge < 18)
        //     Console.WriteLine("Bro call the FBI NOW");
        //     Console.WriteLine("They are on their way"); // This will ALWAYS be printed

        // We can reduce it even more with a ternary conditional, LET'S DO IT

        if (gfAge >= 18)
            Console.WriteLine((gfAge < 80) ? "Your girlfriend is cute Bro, what's her Instagram?" : "Your girlfriend looks like my grandmother....wait a minute 💀");
        else Console.WriteLine("Bro call the FBI NOW");

        // As you can see, our conditional takes up less space, but it is more difficult to read for someone who does not know much about this.
        // It isn't faster either, it does exactly the same thing, so choose the one that is easier to read.

        /*--------*/
        /* Switch */
        /*--------*/

        // No, it's not the Nintendo Switch

        // Unlike the previous ones, the switch takes a single value and compares it with a larger number of options.
        // Each option is a “case”, which is declared within the switch.

        // Change this value to see the other days
        int weekday = 5;

        switch (weekday)
        {
            case 1:
                Console.WriteLine("It's Monday, I don't want to work");
                break;
            case 2:
                Console.WriteLine("It's Tuesday, I don't want to work");
                break;
            case 3:
                Console.WriteLine("It's Wednesday, I don't want to work");
                break;
            case 4:
                Console.WriteLine("It's Thursday, I don't want to work");
                break;
            case 5:
                Console.WriteLine("It's Friday lets gooo, I can finally rest");
                break;
            case 6:
                Console.WriteLine("Saturday, *sleeps all day*");
                break;
            case 7:
                Console.Write("How the fuck is it Sunday?!?!?");
                Console.WriteLine(", bro I don't even enjoy the weekend *starts crying*");
                break;
            default:
                Console.WriteLine("There are no more than 7 days of the week stupid");
                break;
        }

        // If the value matches a “case”, the code within it will be executed until reaching the “break”, which is used to limit the “case” block.
        // If the value does not match any “case”, the code of the “default” block will be executed, which also has its own “break”.

        // And what happens if I forget the “break”?
        // In languages like C++, the program would continue with the next case, and good luck finding that bug.
        // In C# this is a compilation error, so don't worry.

        // What you can do is put several cases together when they do the same thing:
        switch (weekday)
        {
            case 6:
            case 7:
                Console.WriteLine("It's the weekend");
                break;
            default:
                Console.WriteLine("It's not the weekend, go back to work");
                break;
        }

        // [EXTRA]
        // Do you remember that the ternary returns a value? Well, the switch has a version that does that too.
        // It is called a switch expression, and the “_” is its “default”.
        String mood = weekday switch
        {
            5 => "Happy",
            6 or 7 => "Sleeping",
            _ => "I don't want to work",
        };

        Console.WriteLine($"Mood of the day: {mood}");
        // [EXTRA]

        // Now it's your turn, my dear reader.
        // Change the values of gfAge, hasProgrammedInCSharp and weekday, and try to guess what will be printed before running it.
    }

    public Conditionals()
    {
        ModuleName("Conditionals");
        IsSubModule(true);
    }
}
