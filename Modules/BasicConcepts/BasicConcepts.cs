using System;

namespace CodeWithSenko.Modules.BasicConcepts;

/// <summary>
/// Contains the content of the first CodeWithSenko posts, covering the following topics:
/// <list type="bullet">
///     <item><description>Print in Console</description></item>
///     <item><description>Data Types</description></item>
///     <item><description>Strings</description></item>
///     <item><description>Operators</description></item>
///     <item><description>Conditionals</description></item>
///     <item><description>Read From Console (coming soon)</description></item>
///     <item><description>Loops (coming soon)</description></item>
///     <item><description>Guess the Number (coming soon)</description></item>
///     <item><description>Methods (coming soon)</description></item>
/// </list>
/// </summary>
public partial class BasicConcepts : Module
{
    public override Module[] Lessons { get; } =
    [
        new PrintInConsole(),
        new DataTypes(),
        new Strings(),
        new Operators(),
        new Conditionals(),
    ];

    protected override void ModuleBody()
    {
        foreach (Module lesson in Lessons)
        {
            lesson.Execute();
        }
    }

    public BasicConcepts()
    {
        ModuleName("Basic Concepts");
    }
}
