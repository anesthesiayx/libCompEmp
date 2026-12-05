namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        int result;
        while (!int.TryParse(Console.ReadLine(), out result))
        {
            Console.WriteLine("Введите целое число.");
            Console.Write(prompt);
        }
        return result;
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        var input = Console.ReadLine();
        return string.IsNullOrWhiteSpace(input) ? null : input.Trim();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
    {
        Console.Write(prompt);
        var input = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();

        return input is "y" or "yes" or "д" or "да" or "н" or "нет"
            ? input is "y" or "yes" or "д" or "да"
            : false;
    }
}
