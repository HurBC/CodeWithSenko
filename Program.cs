using CodeWithSenko.Modules;
using CodeWithSenko.Modules.BasicConcepts;

namespace CodeWithSenko;

class Program
{
    static readonly Module[] _modules =
    [
        new BasicConcepts(),
    ];

    static int Main(string[] args)
    {
        // Without arguments, we run everything
        if (args.Length == 0)
        {
            foreach (Module module in _modules)
            {
                module.Execute();
            }

            return 0;
        }

        // With an argument, we only run that module or lesson, for example: dotnet run -- strings
        String requested = Simplify(String.Concat(args));

        foreach (Module module in _modules)
        {
            // You can ask for a whole module (basicconcepts) or for only one of its lessons (strings), so we need to check both.
            // For that, we create a list with the module first and then all of its lessons.
            // The “..” takes the elements out of module.Lessons and puts them one by one in the new list, like this:
            // [BasicConcepts, PrintInConsole, DataTypes, Strings, ...]
            // And (Module[]) tells C# that the new list is an array of modules.
            foreach (Module candidate in (Module[])[module, .. module.Lessons])
            {
                // GetType().Name gives us the name of the class, for example “DataTypes”.
                // We simplify it the same way as the text you wrote, so both can be compared.
                if (Simplify(candidate.GetType().Name) == requested)
                {
                    candidate.Execute();

                    return 0;
                }
            }
        }

        Console.WriteLine($"I couldn't find the lesson \"{String.Join(' ', args)}\". These are the ones you can run:");

        foreach (Module module in _modules)
        {
            Console.WriteLine($"- {module.GetType().Name}");

            foreach (Module lesson in module.Lessons)
            {
                Console.WriteLine($"  - {lesson.GetType().Name}");
            }
        }

        return 1;
    }

    // So “DataTypes”, “data-types” and “data types” are all the same lesson
    static String Simplify(String name)
    {
        return name.Replace("-", "").Replace("_", "").Replace(" ", "").ToLowerInvariant();
    }
}
