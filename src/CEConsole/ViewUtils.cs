using libCompEmp.Entities;

namespace CEConsole;

public static class ViewUtils
{
    public static void PrintHeader(string title)
    {
        try
        {
            Console.Clear();
        }
        catch (IOException)
        {
            // Ignore when stdout is redirected
        }

        Console.WriteLine("═══════════════════════════════════════");
        Console.WriteLine($" {title}");
        Console.WriteLine("═══════════════════════════════════════");
    }

    public static void PrintCompanyInfo(Company company)
    {
        Console.WriteLine($"[ID: {company.Id}] {company.Name} (сотрудников: {company.Employees.Count})");
    }

    public static void PrintEmployeeInfo(Employee employee)
    {
        string companyName = employee.Company?.Name ?? "Не указана";
        Console.WriteLine($"  [Emp.ID: {employee.Id}] {employee.Name} → Компания: [{companyName}] (ID компании: {employee.CompanyId})");
    }

    public static void PrintSeparator()
    {
        Console.WriteLine("───────────────────────────────────────");
    }

    public static void PrintMessage(string message)
    {
        Console.WriteLine(message);
    }

    public static void PrintError(string message)
    {
        var previousColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Ошибка: {message}");
        Console.ForegroundColor = previousColor;
    }

    public static void Pause()
    {
        if (Console.IsInputRedirected)
            return;

        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для продолжения...");
        Console.ReadKey(true);
    }
}
