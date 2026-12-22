using System;

namespace CodeWithSenko.Modules.BasicConcepts;

/// <summary>
/// This class contains a more detailed version of the post “Read from console” uploaded on September 24, 2023.
/// </summary>
/// <remarks>
/// <strong>Topics covered:</strong>
/// <list type="bullet">
///     <item><description>Method <see cref="Console.Read()"/></description></item>
///     <item><description>Method <see cref="Console.ReadLine()"/></description></item>
///     <item><description>Method <see cref="Console.ReadKey()"/></description></item>
/// </list>
/// </remarks>
public class ReadFromConsole : Module
{
    protected override void ModuleBody()
    {
        /*-------------------*/
        /* Read from console */
        /*-------------------*/

        // We already know how to make a program show us information in the console,
        // but how can I give information to the program from the console?

        // Well, there are three methods for our program to read the information:
        // - Read
        // - ReadLine
        // - ReadKey

        // [NOTE] This lesson will wait for you to write something, so if it looks frozen, it's your turn.

        /*------*/
        /* Read */
        /*------*/

        // Let's start with Read
        // The Read method will read the first character written in the console after pressing “Enter”
        // and will return a value of type int, which corresponds to the number of that character (its ASCII value, if it is a common one).

        Console.Write("Read (write a character and press Enter): ");

        int x = Console.Read();

        Console.WriteLine(x);

        // If you write a capital S, you will see the number 83.
        // Do you remember when we added 1 to 'A' in the DataTypes lesson? This is the same thing, a char is basically a number.

        // And if we want to see the character and not its number, we must write “(char)” before the value.
        // This is known as explicit casting and allows us to transform values from one type to another (it does not work to convert to strings).
        // In case there was nothing to read, Read returns -1, which is not a character.
        if (x != -1)
        {
            Console.WriteLine((char)x);
        }

        // [IMPORTANT] Read only takes ONE character, so what happens with the rest?
        // It stays there waiting, including the “Enter” you pressed, and the next method that reads will take it.
        // So we use a ReadLine to clean what is left. Try to remove this line and see what happens with your name.
        Console.ReadLine();
        // [END OF IMPORTANT]

        /*----------*/
        /* ReadLine */
        /*----------*/

        // Unlike the Read method, the ReadLine method allows us to read a complete line of text and returns it in the form of a string.

        Console.Write("ReadLine (write your name): ");

        String? name = Console.ReadLine();

        Console.WriteLine("Hello " + name);

        // When you type something (Senko in this case) and press the “Enter” key, our program will show us “Hello Senko”.

        // You may be wondering, “What is that “?” after String?”
        // It means that the variable can also be null, in other words, that it can have no value at all.
        // ReadLine returns null when there is nothing else to read, so C# asks us to keep it in mind.

        // And what if I want to read a number?
        // ReadLine always returns a string, even if you write 18. We will see how to convert it in the Guess The Number lesson.

        /*---------*/
        /* ReadKey */
        /*---------*/

        // Unlike the Read and ReadLine methods, the ReadKey method doesn't wait for the “Enter”, it reads the key at the moment you press it.
        // It returns an object (in OOP we will see more about this) of type ConsoleKeyInfo.
        // This object contains the information of the key pressed, and if it was pressed next to a modifier key (Shift, Ctrl or Alt).

        // ReadKey needs a real keyboard, so if the input comes from another place (a file, for example) it throws an error.
        // That's why we check it first.
        if (Console.IsInputRedirected)
        {
            Console.WriteLine("\nThere is no keyboard here, so we skip ReadKey");
            return;
        }

        Console.Write("ReadKey (press any key): ");

        ConsoleKeyInfo key = Console.ReadKey();

        Console.WriteLine();
        Console.WriteLine($"Character: {key.KeyChar}");
        Console.WriteLine($"Key: {key.Key}");
        Console.WriteLine($"With Shift? {key.Modifiers.HasFlag(ConsoleModifiers.Shift)}");
        Console.WriteLine($"With Alt? {key.Modifiers.HasFlag(ConsoleModifiers.Alt)}");
        Console.WriteLine($"With Control? {key.Modifiers.HasFlag(ConsoleModifiers.Control)}");

        // [EXTRA]
        // Does HasFlag sound familiar? Modifiers saves each key in a bit, just like the Senko status in the Operators lesson.
        // See? I told you it was useful.
        // [EXTRA]
    }

    public ReadFromConsole()
    {
        ModuleName("Read From Console");
        IsSubModule(true);
    }
}
