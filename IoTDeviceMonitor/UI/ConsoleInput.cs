using IoTDeviceMonitor.Exceptions;

namespace IoTDeviceMonitor.UI;

/// <summary>
/// Safe console input. Every method re-prompts on invalid input instead of throwing,
/// so bad user input can never crash the application. Typing "cancel" aborts the current operation.
/// </summary>
public static class ConsoleInput
{
    public static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        var line = Console.ReadLine();
        if (line == null) throw new EndOfInputException();
        return line.Trim();
    }

    /// <summary>Reads text until <paramref name="validate"/> returns null (= valid). "cancel" aborts.</summary>
    public static string ReadValidated(string prompt, Func<string, string?> validate)
    {
        while (true)
        {
            var input = ReadLine(prompt);
            if (input.Equals("cancel", StringComparison.OrdinalIgnoreCase))
                throw new OperationCanceledException();

            var error = validate(input);
            if (error == null) return input;
            ConsoleUi.Error($"  Invalid input: {error}");
        }
    }

    /// <summary>Reads an optional value; an empty entry returns null (meaning "keep current").</summary>
    public static string? ReadOptional(string prompt, Func<string, string?> validate)
    {
        while (true)
        {
            var input = ReadLine(prompt);
            if (input.Length == 0) return null;
            if (input.Equals("cancel", StringComparison.OrdinalIgnoreCase))
                throw new OperationCanceledException();

            var error = validate(input);
            if (error == null) return input;
            ConsoleUi.Error($"  Invalid input: {error}");
        }
    }

    /// <summary>Shows a numbered list of options and returns the zero-based index chosen.</summary>
    public static int ReadChoice(string title, IReadOnlyList<string> options)
    {
        Console.WriteLine(title);
        for (int i = 0; i < options.Count; i++)
            Console.WriteLine($"  {i + 1}. {options[i]}");

        var input = ReadValidated("Choose an option: ", text =>
            int.TryParse(text, out var n) && n >= 1 && n <= options.Count
                ? null
                : $"enter a number between 1 and {options.Count}.");
        return int.Parse(input) - 1;
    }

    public static T ReadEnum<T>(string title) where T : struct, Enum
    {
        var values = Enum.GetValues<T>();
        var index = ReadChoice(title, values.Select(v => v.ToString()).ToList());
        return values[index];
    }

    public static bool Confirm(string question)
    {
        var answer = ReadValidated($"{question} (y/n): ", text =>
            text.Equals("y", StringComparison.OrdinalIgnoreCase) || text.Equals("n", StringComparison.OrdinalIgnoreCase)
                ? null
                : "please answer y or n.");
        return answer.Equals("y", StringComparison.OrdinalIgnoreCase);
    }
}