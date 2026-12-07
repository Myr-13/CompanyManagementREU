using libCompEmp;
using libCompEmp.Entities;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repository;

    public Menu()
    {
        _repository = AppContextInitializer.CreateRepository();
    }

    public void Run()
    {
        bool running = true;
        while (running)
        {
            ViewUtils.PrintHeader("Главное меню");
            ViewUtils.PrintMessage("1. Управление компаниями");
            ViewUtils.PrintMessage("2. Управление сотрудниками");
            ViewUtils.PrintMessage("3. Просмотр данных");
            ViewUtils.PrintMessage("4. Очистка всех данных");
            ViewUtils.PrintMessage("5. Выход");
            ViewUtils.PrintSeparator();

            if (Console.IsInputRedirected && Console.In.Peek() == -1)
                break;

            int choice = ConsoleInput.ReadInt("Выберите пункт меню: ");
            switch (choice)
            {
                case 1:
                    RunCompaniesMenu();
                    break;
                case 2:
                    RunEmployeesMenu();
                    break;
                case 3:
                    ViewAllData();
                    break;
                case 4:
                    ClearAllData();
                    break;
                case 5:
                    running = false;
                    ViewUtils.PrintMessage("Завершение работы...");
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт меню. Выберите от 1 до 5.");
                    ViewUtils.Pause();
                    break;
            }
        }
    }

    private void RunCompaniesMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            ViewUtils.PrintMessage("1. Добавить компанию");
            ViewUtils.PrintMessage("2. Показать список компаний");
            ViewUtils.PrintMessage("3. Обновить компанию");
            ViewUtils.PrintMessage("4. Удалить компанию");
            ViewUtils.PrintMessage("5. Назад");
            ViewUtils.PrintSeparator();

            if (Console.IsInputRedirected && Console.In.Peek() == -1)
                break;

            int choice = ConsoleInput.ReadInt("Выберите пункт меню: ");
            switch (choice)
            {
                case 1:
                    AddCompany();
                    break;
                case 2:
                    ListCompanies();
                    break;
                case 3:
                    UpdateCompany();
                    break;
                case 4:
                    RemoveCompany();
                    break;
                case 5:
                    back = true;
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт меню. Выберите от 1 до 5.");
                    ViewUtils.Pause();
                    break;
            }
        }
    }

    private void RunEmployeesMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            ViewUtils.PrintMessage("1. Добавить сотрудника");
            ViewUtils.PrintMessage("2. Показать сотрудников");
            ViewUtils.PrintMessage("3. Обновить сотрудника");
            ViewUtils.PrintMessage("4. Удалить сотрудника");
            ViewUtils.PrintMessage("5. Назад");
            ViewUtils.PrintSeparator();

            if (Console.IsInputRedirected && Console.In.Peek() == -1)
                break;

            int choice = ConsoleInput.ReadInt("Выберите пункт меню: ");
            switch (choice)
            {
                case 1:
                    AddEmployee();
                    break;
                case 2:
                    ListEmployees();
                    break;
                case 3:
                    UpdateEmployee();
                    break;
                case 4:
                    RemoveEmployee();
                    break;
                case 5:
                    back = true;
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт меню. Выберите от 1 до 5.");
                    ViewUtils.Pause();
                    break;
            }
        }
    }

    private void AddCompany()
    {
        ViewUtils.PrintHeader("Добавление компании");
        string? name = ConsoleInput.ReadString("Введите название компании: ");

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название компании не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        Company? company = _repository.AddCompany(name);
        if (company == null)
        {
            ViewUtils.PrintError("Не удалось создать компанию.");
        }
        else
        {
            ViewUtils.PrintMessage($"Компания '{company.Name}' успешно создана (ID: {company.Id}).");
        }

        ViewUtils.Pause();
    }

    private void ListCompanies()
    {
        ViewUtils.PrintHeader("Список компаний");
        var companies = _repository.GetCompanies().ToList();

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Список компаний пуст.");
        }
        else
        {
            foreach (var company in companies)
            {
                ViewUtils.PrintCompanyInfo(company);
            }
        }

        ViewUtils.Pause();
    }

    private void UpdateCompany()
    {
        ViewUtils.PrintHeader("Обновление компании");
        Company? company = FindCompanyByInput();
        if (company == null)
        {
            ViewUtils.Pause();
            return;
        }

        ViewUtils.PrintCompanyInfo(company);
        string? newName = ConsoleInput.ReadString("Введите новое название компании: ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Название компании не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        var updated = new Company(newName, company.Id)
        {
            Employees = new List<Employee>(company.Employees)
        };

        Company? result = _repository.UpdateCompany(updated);
        if (result == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
        }
        else
        {
            ViewUtils.PrintMessage($"Компания (ID: {result.Id}) обновлена. Новое название: '{result.Name}'.");
        }

        ViewUtils.Pause();
    }

    private void RemoveCompany()
    {
        ViewUtils.PrintHeader("Удаление компании");
        Company? company = FindCompanyByInput();
        if (company == null)
        {
            ViewUtils.Pause();
            return;
        }

        ViewUtils.PrintCompanyInfo(company);
        if (!ConsoleInput.Confirm($"Подтвердите удаление компании '{company.Name}' (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            ViewUtils.Pause();
            return;
        }

        _repository.RemoveCompany(company);
        ViewUtils.PrintMessage("Компания и связанные сотрудники удалены.");
        ViewUtils.Pause();
    }

    private void AddEmployee()
    {
        ViewUtils.PrintHeader("Добавление сотрудника");
        Company? company = FindCompanyByInput();
        if (company == null)
        {
            ViewUtils.Pause();
            return;
        }

        string? name = ConsoleInput.ReadString("Введите имя сотрудника: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя сотрудника не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        Employee? employee = _repository.AddEmployee(name, company.Id);
        if (employee == null)
        {
            ViewUtils.PrintError("Не удалось добавить сотрудника.");
        }
        else
        {
            ViewUtils.PrintMessage($"Сотрудник '{employee.Name}' (ID: {employee.Id}) добавлен в компанию '{company.Name}'.");
        }

        ViewUtils.Pause();
    }

    private void ListEmployees()
    {
        ViewUtils.PrintHeader("Список сотрудников компании");
        Company? company = FindCompanyByInput();
        if (company == null)
        {
            ViewUtils.Pause();
            return;
        }

        var employees = _repository.GetEmployees(company).ToList();
        ViewUtils.PrintCompanyInfo(company);
        ViewUtils.PrintSeparator();

        if (employees.Count == 0)
        {
            ViewUtils.PrintMessage("В этой компании нет сотрудников.");
        }
        else
        {
            foreach (var employee in employees)
            {
                ViewUtils.PrintEmployeeInfo(employee);
            }
        }

        ViewUtils.Pause();
    }

    private void UpdateEmployee()
    {
        ViewUtils.PrintHeader("Обновление сотрудника");
        Company? company = FindCompanyByInput();
        if (company == null)
        {
            ViewUtils.Pause();
            return;
        }

        Employee? employee = FindEmployeeByInput(company.Id);
        if (employee == null)
        {
            ViewUtils.Pause();
            return;
        }

        ViewUtils.PrintEmployeeInfo(employee);
        string? newName = ConsoleInput.ReadString("Введите новое имя сотрудника: ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Имя сотрудника не может быть пустым.");
            ViewUtils.Pause();
            return;
        }

        var updated = new Employee(newName, employee.Id, company);
        Employee? result = _repository.UpdateEmployee(updated, company);
        if (result == null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
        }
        else
        {
            ViewUtils.PrintMessage($"Сотрудник (ID: {result.Id}) обновлён. Новое имя: '{result.Name}'.");
        }

        ViewUtils.Pause();
    }

    private void RemoveEmployee()
    {
        ViewUtils.PrintHeader("Удаление сотрудника");
        Company? company = FindCompanyByInput();
        if (company == null)
        {
            ViewUtils.Pause();
            return;
        }

        Employee? employee = FindEmployeeByInput(company.Id);
        if (employee == null)
        {
            ViewUtils.Pause();
            return;
        }

        ViewUtils.PrintEmployeeInfo(employee);
        if (!ConsoleInput.Confirm($"Подтвердите удаление сотрудника '{employee.Name}' (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            ViewUtils.Pause();
            return;
        }

        _repository.RemoveEmployee(employee, company);
        ViewUtils.PrintMessage("Сотрудник удалён.");
        ViewUtils.Pause();
    }

    private void ViewAllData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = _repository.GetCompanies().ToList();
        ViewUtils.PrintMessage($"Всего компаний: {companies.Count}");
        ViewUtils.PrintSeparator();

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Данные отсутствуют.");
            ViewUtils.Pause();
            return;
        }

        foreach (var company in companies)
        {
            ViewUtils.PrintCompanyInfo(company);
            var employees = _repository.GetEmployees(company).ToList();
            if (employees.Count == 0)
            {
                ViewUtils.PrintMessage("  Сотрудников нет.");
            }
            else
            {
                foreach (var employee in employees)
                {
                    ViewUtils.PrintEmployeeInfo(employee);
                }
            }
        }

        ViewUtils.Pause();
    }

    private void ClearAllData()
    {
        ViewUtils.PrintHeader("Очистка всех данных");
        if (!ConsoleInput.Confirm("Вы уверены, что хотите удалить все компании и сотрудников? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            ViewUtils.Pause();
            return;
        }

        foreach (var company in _repository.Context.Companies)
        {
            foreach (var employee in company.Employees)
            {
                employee.Company = null;
                employee.CompanyId = 0;
            }

            company.Employees.Clear();
        }

        _repository.Context.Companies.Clear();
        ViewUtils.PrintMessage("Все данные успешно очищены.");
        ViewUtils.Pause();
    }

    private Company? FindCompanyByInput()
    {
        int id = ConsoleInput.ReadInt("Введите ID компании: ");
        if (id <= 0)
        {
            ViewUtils.PrintError("ID должен быть положительным числом.");
            return null;
        }

        Company? company = _repository.GetCompany(id);
        if (company == null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            return null;
        }

        return company;
    }

    private Employee? FindEmployeeByInput(int companyId)
    {
        int id = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        if (id <= 0)
        {
            ViewUtils.PrintError("ID должен быть положительным числом.");
            return null;
        }

        Employee? employee = _repository.GetEmployee(id, companyId);
        if (employee == null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            return null;
        }

        return employee;
    }
}
