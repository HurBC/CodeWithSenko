using System;

namespace CodeWithSenko.Modules.BasicConcepts;

/// <summary>
/// This class contains a more detailed version of the posts:
/// <list type="table">
///     <item>
///         <term>Methods</term>
///         <description>October 4, 2023</description>
///     </item>
///     <item>
///         <term>More about methods</term>
///         <description>October 9, 2023</description>
///     </item>
/// </list>
/// </summary>
/// <remarks>
/// <strong>Topics covered:</strong>
/// <list type="bullet">
///     <item><description>Static and instance methods.</description></item>
///     <item><description>Void and return methods.</description></item>
///     <item><description>Parameters and optional parameters.</description></item>
///     <item><description>Overloaded methods.</description></item>
///     <item><description>Recursive methods.</description></item>
/// </list>
/// </remarks>
public class Methods : Module
{
    // What the fuck is a method?

    // Actually 🤓
    // A method is a block of instructions with a name, that can be repeated multiple times without rewriting it.
    // You have been using them since the first lesson: WriteLine is a method, and so are ReadLine, Replace and Parse.

    // Methods can be classified according to their declaration and return type.
    // By declaration:
    // - Static methods
    // - Instance methods
    // By return type:
    // - Void methods
    // - Return methods

    // This time, the lesson is not only inside ModuleBody, because methods are declared inside the class and outside the other methods.
    // So first we declare them, and at the end, in ModuleBody, we invoke them.

    /*----------------*/
    /* Static methods */
    /*----------------*/

    // Static methods are methods that belong to the class itself.
    // To invoke them, you must use the name of the class together with the name of the method, like Console.WriteLine().
    // To declare one, we use the reserved word “static”, followed by the type of method and its name.
    static void SayHello()
    {
        Console.WriteLine("Hello World");
    }

    /*------------------*/
    /* Instance methods */
    /*------------------*/

    // Unlike static methods, instance methods require an object of their class before they can be called.
    // These methods, rather than belonging to the class, belong to the instance of the class, or in other words, to the object.
    // To declare one, it is not necessary to write the word “static”, only the type of method with its name.
    void Presentation()
    {
        Console.WriteLine("I'm Senko");
    }

    /*--------------*/
    /* Void methods */
    /*--------------*/

    // Void methods are those that do not return any value, they execute their code without returning anything.
    // This type of method is useful when you need to perform an action, such as printing to the console or changing the value of a variable.
    static void VoidMethod()
    {
        Console.WriteLine("I feel void every day");
    }

    /*----------------*/
    /* Return methods */
    /*----------------*/

    // Unlike void methods, return methods do return a value, which can be of any data type.
    // They are declared by changing the word “void” for the data type that the method will return.
    static String ReturnMethod()
    {
        return "WAKE UP WAKE UP WAKE UP WAKE UP";
    }

    // As you can see, static/instance and void/return can be combined as you want
    int Addition()
    {
        return 6 + 5;
    }

    /*------------*/
    /* Parameters */
    /*------------*/

    // The parameters of a method help us to make it more reusable.
    // They can be of any data type, and must be declared within the parentheses of the method and separated by commas.

    // Method with only one parameter
    static void SaySomething(String value)
    {
        Console.WriteLine(value);
    }

    // Method with more than one parameter
    static void YourNameAndAge(String name, int age)
    {
        Console.WriteLine("Your name is: " + name);
        Console.WriteLine("Your age is: " + age);
    }

    /* Optional parameters */
    // Optional parameters give us the flexibility to omit certain arguments when invoking the method.
    // If we don't give them a value, they will use the one that we wrote in the declaration.
    // It should be noted that the optional parameters must always go at the end of the parameter list.
    static void SayHelloTo(String name = "guest")
    {
        Console.WriteLine("Hello " + name);
    }

    /*--------------------*/
    /* Overloaded methods */
    /*--------------------*/

    // Do you remember when I said in the Strings lesson that we would talk about overloading? Well, the day has come.
    // Overloaded methods are methods with the same name that receive different parameters: in their type, in their number or in their order.
    // C# knows which one to use by looking at the arguments you give it.
    static void Message()
    {
        Console.WriteLine("Default Message");
    }

    static void Message(String name)
    {
        Console.WriteLine("Hello " + name);
    }

    static void Message(int num)
    {
        Console.WriteLine("The written number is " + num);
    }

    static void Message(int num, int num2)
    {
        int result = num + num2;

        Console.WriteLine("The written number is " + result);
    }

    // But be careful, changing only the return type is not overloading, this will cause a compilation error:
    // static int Message() { return 1; }

    /*-------------------*/
    /* Recursive methods */
    /*-------------------*/

    // In the post, this part was only the title, so here is the explanation I owed you.

    // A recursive method is a method that calls itself.
    // It sounds strange, but it is like a loop: the method repeats itself until a condition tells it to stop.
    // That condition is called the “base case”, and it is the most important part.
    static void Countdown(int number)
    {
        // Base case: when we get to 0, we stop
        if (number == 0)
        {
            Console.WriteLine("BOOM!!!!");

            return;
        }

        Console.WriteLine(number);

        // The method calls itself, but with a smaller number, so each time it is closer to the base case
        Countdown(number - 1);
    }

    // A classic example is the factorial, which multiplies a number by all the ones below it:
    // 5! = 5 * 4 * 3 * 2 * 1 = 120
    // If you look closely, 5! is the same as 5 * 4!, and 4! is the same as 4 * 3!, and so on until we get to 1.
    static int Factorial(int number)
    {
        if (number <= 1) return 1;

        return number * Factorial(number - 1);
    }

    // Let's take it step by step with Factorial(3):
    // Factorial(3) -> 3 * Factorial(2)
    // Factorial(2) -> 2 * Factorial(1)
    // Factorial(1) -> 1 (base case, now we go back)
    // Factorial(2) -> 2 * 1 = 2
    // Factorial(3) -> 3 * 2 = 6

    // [IMPORTANT] What happens if I forget the base case?
    // Each call uses a little bit of a memory called the stack, and it is not infinite.
    // So the program will call itself until the stack is full, and then it will crash with the famous StackOverflow.
    // Yes, that's where the name of the page that solves all our problems comes from.
    // [END OF IMPORTANT]

    protected override void ModuleBody()
    {
        // To invoke a static method, we must write the name of the method followed by parentheses “()”.
        // Since we are within the same class to which the method belongs, it is not necessary to write the name of the class.
        SayHello();

        // But if you want to write it, it is the same
        Methods.SayHello();

        // To invoke an instance method, it is necessary to create an object, or instance, of the class to which our method belongs.
        // In this case, our method belongs to the class “Methods”, which is this lesson.

        // Class instance
        Methods example = new Methods();

        // Method invocation
        example.Presentation();

        // [EXTRA]
        // ModuleBody is also an instance method (it doesn't have the word “static”), so here we are already inside an object.
        // That's why this works too, and “this” means “the object where we are”:
        this.Presentation();
        // [EXTRA]

        VoidMethod();

        // Return methods give us a value, so we can save it in a variable or use it directly
        String wakeUp = ReturnMethod();

        Console.WriteLine(wakeUp);
        Console.WriteLine("The addition is: " + example.Addition());

        // To invoke a method with parameters, we must give it the arguments, with the same data type and in the same order.
        // The parameter is the variable in the declaration, and the argument is the value that we give it.
        SaySomething("Something");
        YourNameAndAge("Senko", 800);

        // With optional parameters we can omit the argument
        SayHelloTo();
        SayHelloTo("Senko");

        // Same name, different parameters
        Message();
        Message("Senko");
        Message(3);
        Message(3, 3);

        Countdown(3);
        Console.WriteLine("The factorial of 5 is: " + Factorial(5));

        // [EXTRA]
        // In the post I said that there must never be methods inside other methods, but that's not completely true.
        // C# has local functions, which are methods that only exist inside another method:
        int Multiply(int a, int b)
        {
            return a * b;
        }

        Console.WriteLine("Local function: " + Multiply(4, 2));
        // They are useful when nobody else needs that code, but don't abuse them.
        // [EXTRA]

        // Now it's your turn, my dear reader.
        // Can you do the Countdown with a loop? And the for loop of the Loops lesson with a recursive method?
    }

    public Methods()
    {
        ModuleName("Methods");
        IsSubModule(true);
    }
}
