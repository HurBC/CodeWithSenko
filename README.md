# CodeWithSenko

<div align="center">
    <img width="500" height="500" alt="Senko-San Logo" src="https://github.com/user-attachments/assets/7352faba-ca25-4d9a-befa-d7741dbc6199" />
    <br/>
    <h3>The "Iceberg" of C# Programming</h3>
    <p><i>"What you see on the surface is just syntax. The real magic happens below."</i></p>
</div>

---

## ❄️ Why This Repository is Different? (The "Deep Dive")

This repository isn't just another generic C# tutorial. It serves as the **technical "Deep Dive"** companion to the **CodeWithSenko** series on Instagram.

This is a resource for both beginners who want to build a strong foundation and experienced developers looking to understand what happens under the hood of .NET.

---

## 🗺️ Module Roadmap

### 🟢 Module: Basic Concepts
*   **Print In Console**
    *   *Based on post: "Print in console" (Sep 16, 2023)*
    *   Covers the essential `Console` class methods:
        *   `WriteLine()`: Printing with line breaks.
        *   `Write()`: Continuous printing without line breaks.
*   **Data Types**
    *   *Based on post: "Data Types" (Sep 16, 2023)*
    *   Explores the primitive building blocks of C#:
        *   **Integrals**: From 8-bit `byte`/`sbyte` to 64-bit `long`/`ulong`.
        *   **Floating Point**: The precision differences between `float` (6-9 significant digits), `double` (15-17), and `decimal` (28-29).
        *   **Booleans & Chars**: Logic flags and Unicode character storage.
*   **Strings**
    *   *Based on posts: "The Truth Behind Strings" (Nov 13, 2023) & "Strings 2" (Nov 15, 2023)*
    *   A deep dive into the reference type that behaves like a primitive:
        *   **Immutability**: Why modifying a string actually creates a new one.
        *   **Manipulation**: `IndexOf`, `Substring`, `Replace`, `ToUpper`/`ToLower`.
        *   **Composition**: Concatenation vs. Interpolation (`$""`) vs. Formatting.
*   **Operators**
    *   *Based on post: "Operators && Conditionals part 1" (Sep 19, 2023)*
    *   Our most comprehensive module to date. It goes far beyond simple math:
        *   **Arithmetic**: Standard operations plus the nuances of `++` and `--` prefix/postfix execution order.
        *   **Logical & Comparative**: Boolean logic gates (AND `&&`, OR `||`, NOT `!`) and relationals.
        *   **Bitwise Engineering**: Direct memory manipulation using Bitwise AND `&`, OR `|`, XOR `^`, NOT `~`.
        *   **Bit Shifting**: Moving bits with Left Shift `<<` and Right Shift `>>` (including the unsigned shift `>>>`), and how they relate to multiplying/dividing by powers of two.
        *   **Binary Secrets**: Understanding Two's Complement for negative number representation.
*   **Conditionals**
    *   *Based on posts: "Operators && Conditionals part 1" (Sep 19, 2023) & "Conditionals part 2" (Sep 22, 2023)*
    *   How to make your program take decisions:
        *   **The basics**: `if`, `else if`, `else`, and why their order matters.
        *   **Shorter versions**: The ternary operator `?:`, nested and single line conditionals.
        *   **Switch**: `case`, `break`, `default`, and an extra on switch expressions.
*   **Read From Console**
    *   *Based on post: "Read from console" (Sep 24, 2023)*
    *   How to give information to your program: `Read()`, `ReadLine()` and `ReadKey()`.
*   **Loops**
    *   *Based on posts: "Loops part 1" (Sep 26, 2023) & "Loops part 2" (Sep 28, 2023)*
    *   `for`, `foreach`, `while` and `do-while`, how to make an infinite loop (and how not to), and `break`/`continue`.
*   **Guess The Number**
    *   *Based on post: "Guess the number" (Oct 2, 2023)*
    *   Our first mini project: a game that uses everything from the previous lessons.
*   **Methods**
    *   *Based on posts: "Methods" (Oct 4, 2023) & "More about methods" (Oct 9, 2023)*
    *   Static, instance, void and return methods, plus parameters, overloading and recursion.

---

## 🚀 How to Execute

To run the project and see the code in action:

0.  **Requirements**: the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (the project targets `net10.0`). You can check your version with `dotnet --version`.

1.  **Clone the repository**:
    ```bash
    git clone https://github.com/HurBC/CodeWithSenko.git
    cd CodeWithSenko
    ```

2.  **Run the project**:
    From the repository root (where `CodeWithSenko.csproj` is), run:
    ```bash
    dotnet run
    ```
    *This will execute the `BasicConcepts` flow, running through the examples sequentially. Some lessons (`ReadFromConsole` and `GuessTheNumber`) will ask you to write something.*

3.  **Run only one lesson** (optional):
    ```bash
    dotnet run -- strings
    ```
    *You can write the name as `DataTypes`, `data-types` or `data types`. If the lesson doesn't exist, you will see the list of the available ones.*

---

## 🏗️ Internal Architecture

> *Note: This section is for contributors and curious developers who want to understand the framework behind the lessons.*

The project uses a custom **Module Pattern** to manage lessons efficiently.

### The `Module` Class
Located in `Modules/Module.cs`, this is the abstract base class for all lessons. It handles the lifecycle of the code execution:
1.  **Configuration**: Uses `ModuleName(string)` and `IsSubModule(bool)` to set up metadata.
2.  **Execution Flow**: The `public void Execute()` method handles the UI formatting (headers, separators) and then invokes the logic.
3.  **Encapsulation**: The actual lesson code resides in the `protected override void ModuleBody()` method, isolating the logic from the execution harness.
4.  **Lessons**: A module that groups lessons (like `BasicConcepts`) lists them in `Lessons`. Creating a lesson doesn't run it, you need to call `Execute()`: `new Strings().Execute()`.

```csharp
public abstract class Module
{
    public virtual Module[] Lessons => [];
    protected abstract void ModuleBody();
    public void Execute() { ... }
}
```

---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
