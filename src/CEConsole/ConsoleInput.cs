namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            string? input = Console.ReadLine();
            if (input is null)
                return 0;

            if (int.TryParse(input.Trim(), out var result))
                return result;

            Console.WriteLine("Введите корректное число.");
            Console.Write(prompt);
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (input is null)
                return false;

            switch (input)
            {
                case "y":
                case "yes":
                case "д":
                case "да":
                    return true;
                case "n":
                case "no":
                case "н":
                case "нет":
                    return false;
                default:
                    Console.WriteLine("Введите 'y' (да) или 'n' (нет).");
                    break;
            }
        }
    }
}
