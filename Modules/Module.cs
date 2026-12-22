using System;

namespace CodeWithSenko.Modules;

public abstract class Module
{
    // The lessons inside this module. A lesson has none, so by default the list is empty.
    public virtual Module[] Lessons => [];

    protected abstract void ModuleBody();

    protected void ModuleName(String name)
    {
        _name = name;
    }

    protected void IsSubModule(bool isSubModule)
    {
        _isSubModule = isSubModule;
    }

    public void Execute()
    {
        String moduleName = _name + " Module";

        String separator = _isSubModule ? "" : $"/{new String('*', moduleName.Length + 4)}/";

        Console.WriteLine(separator);
        Console.WriteLine($"/* {_name ?? ""} Module */");
        Console.WriteLine(separator);

        ModuleBody();
    }

    String? _name;
    bool _isSubModule = false;
}
