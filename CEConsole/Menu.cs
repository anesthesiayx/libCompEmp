using libCompEmp;

namespace CEConsole;

public class Menu
{
    private readonly Repository _repo;
    private readonly ApplicationContext _context;

    public Menu(Repository repository, ApplicationContext context)
    {
        _repo = repository;
        _context = context;
    }

    public void Run()
    {
        bool exit = false;
        while (!exit)
        {
            ViewUtils.PrintHeader("Менеджмент компаний и сотрудников");
            Console.WriteLine("1. Управление компаниями");
            Console.WriteLine("2. Управление сотрудниками");
            Console.WriteLine("3. Просмотр данных");
            Console.WriteLine("4. Очистка всех данных");
            Console.WriteLine("5. Выход");
            Console.WriteLine();
            Console.Write("Выберите пункт: ");

            var choice = Console.ReadLine()?.Trim();
            switch (choice)
            {
                case "1":
                    CompaniesSubMenu();
                    break;
                case "2":
                    EmployeesSubMenu();
                    break;
                case "3":
                    ViewData();
                    break;
                case "4":
                    ClearAllData();
                    break;
                case "5":
                    exit = true;
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт меню. Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private void CompaniesSubMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление компаниями");
            Console.WriteLine("1. Добавить компанию");
            Console.WriteLine("2. Просмотреть все компании");
            Console.WriteLine("3. Обновить компанию");
            Console.WriteLine("4. Удалить компанию");
            Console.WriteLine("5. Назад");
            Console.WriteLine();
            Console.Write("Выберите пункт: ");

            var choice = Console.ReadLine()?.Trim();
            switch (choice)
            {
                case "1":
                    AddCompany();
                    break;
                case "2":
                    ListCompanies();
                    break;
                case "3":
                    UpdateCompany();
                    break;
                case "4":
                    DeleteCompany();
                    break;
                case "5":
                    back = true;
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт. Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private void EmployeesSubMenu()
    {
        bool back = false;
        while (!back)
        {
            ViewUtils.PrintHeader("Управление сотрудниками");
            Console.WriteLine("1. Добавить сотрудника");
            Console.WriteLine("2. Просмотреть сотрудников компании");
            Console.WriteLine("3. Обновить сотрудника");
            Console.WriteLine("4. Удалить сотрудника");
            Console.WriteLine("5. Назад");
            Console.WriteLine();
            Console.Write("Выберите пункт: ");

            var choice = Console.ReadLine()?.Trim();
            switch (choice)
            {
                case "1":
                    AddEmployee();
                    break;
                case "2":
                    ListEmployees();
                    break;
                case "3":
                    UpdateEmployee();
                    break;
                case "4":
                    DeleteEmployee();
                    break;
                case "5":
                    back = true;
                    break;
                default:
                    ViewUtils.PrintError("Неверный пункт. Нажмите Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private void AddCompany()
    {
        ViewUtils.PrintHeader("Добавление компании");
        var name = ConsoleInput.ReadString("Введите название компании: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
            Console.ReadLine();
            return;
        }

        try
        {
            var company = _repo.AddCompany(name);
            if (company is null)
            {
                ViewUtils.PrintError("Не удалось создать компанию.");
            }
            else
            {
                ViewUtils.PrintMessage($"Компания «{company.Name}» создана с ID = {company.Id}");
            }
        }
        catch (ArgumentException ex)
        {
            ViewUtils.PrintError(ex.Message);
        }

        Console.WriteLine("Нажмите Enter для продолжения...");
        Console.ReadLine();
    }

    private void ListCompanies()
    {
        ViewUtils.PrintHeader("Список компаний");
        var companies = _repo.GetCompanies().ToList();
        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Компаний нет.");
        }
        else
        {
            foreach (var c in companies)
            {
                ViewUtils.PrintCompanyInfo(c);
                ViewUtils.PrintSeparator();
            }
        }
        Console.WriteLine("Нажмите Enter для продолжения...");
        Console.ReadLine();
    }

    private void UpdateCompany()
    {
        ViewUtils.PrintHeader("Обновление компании");
        var id = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(id);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadLine();
            return;
        }

        var newName = ConsoleInput.ReadString($"Новое название (текущее: {company.Name}): ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Название не может быть пустым.");
            Console.ReadLine();
            return;
        }

        try
        {
            company.Name = newName;
            var updated = _repo.UpdateCompany(company);
            if (updated is null)
                ViewUtils.PrintError("Не удалось обновить компанию.");
            else
                ViewUtils.PrintMessage($"Компания обновлена: {updated.Name}");
        }
        catch (ArgumentException ex)
        {
            ViewUtils.PrintError(ex.Message);
        }

        Console.ReadLine();
    }

    private void DeleteCompany()
    {
        ViewUtils.PrintHeader("Удаление компании");
        var id = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(id);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadLine();
            return;
        }

        if (!ConsoleInput.Confirm($"Удалить компанию «{company.Name}» и всех её сотрудников? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Console.ReadLine();
            return;
        }

        _repo.RemoveCompany(company);
        ViewUtils.PrintMessage("Компания удалена.");
        Console.ReadLine();
    }

    private void AddEmployee()
    {
        ViewUtils.PrintHeader("Добавление сотрудника");
        var companyId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadLine();
            return;
        }

        var name = ConsoleInput.ReadString("Введите имя сотрудника: ");
        if (string.IsNullOrWhiteSpace(name))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
            Console.ReadLine();
            return;
        }

        var emp = _repo.AddEmployee(name, company);
        if (emp is null)
            ViewUtils.PrintError("Не удалось добавить сотрудника.");
        else
            ViewUtils.PrintMessage($"Сотрудник «{emp.Name}» добавлен с ID = {emp.Id} в компанию «{company.Name}»");

        Console.ReadLine();
    }

    private void ListEmployees()
    {
        ViewUtils.PrintHeader("Сотрудники компании");
        var companyId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadLine();
            return;
        }

        var employees = _repo.GetEmployees(company).ToList();
        if (employees.Count == 0)
        {
            ViewUtils.PrintMessage("У компании нет сотрудников.");
        }
        else
        {
            foreach (var e in employees)
                ViewUtils.PrintEmployeeInfo(e);
        }
        Console.ReadLine();
    }

    private void UpdateEmployee()
    {
        ViewUtils.PrintHeader("Обновление сотрудника");
        var companyId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadLine();
            return;
        }

        var empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        var emp = _repo.GetEmployee(empId, companyId);
        if (emp is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            Console.ReadLine();
            return;
        }

        var newName = ConsoleInput.ReadString($"Новое имя (текущее: {emp.Name}): ");
        if (string.IsNullOrWhiteSpace(newName))
        {
            ViewUtils.PrintError("Имя не может быть пустым.");
            Console.ReadLine();
            return;
        }

        try
        {
            emp.Name = newName;
            var updated = _repo.UpdateEmployee(emp, company);
            if (updated is null)
                ViewUtils.PrintError("Не удалось обновить.");
            else
                ViewUtils.PrintMessage($"Сотрудник обновлён: {updated.Name}");
        }
        catch (ArgumentException ex)
        {
            ViewUtils.PrintError(ex.Message);
        }

        Console.ReadLine();
    }

    private void DeleteEmployee()
    {
        ViewUtils.PrintHeader("Удаление сотрудника");
        var companyId = ConsoleInput.ReadInt("Введите ID компании: ");
        var company = _repo.GetCompany(companyId);
        if (company is null)
        {
            ViewUtils.PrintError("Компания не найдена.");
            Console.ReadLine();
            return;
        }

        var empId = ConsoleInput.ReadInt("Введите ID сотрудника: ");
        var emp = _repo.GetEmployee(empId, companyId);
        if (emp is null)
        {
            ViewUtils.PrintError("Сотрудник не найден.");
            Console.ReadLine();
            return;
        }

        if (!ConsoleInput.Confirm($"Удалить сотрудника «{emp.Name}»? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Console.ReadLine();
            return;
        }

        _repo.RemoveEmployee(emp, company);
        ViewUtils.PrintMessage("Сотрудник удалён.");
        Console.ReadLine();
    }

    private void ViewData()
    {
        ViewUtils.PrintHeader("Просмотр данных");
        var companies = _repo.GetCompanies().ToList();
        Console.WriteLine($"Всего компаний: {companies.Count}");
        Console.WriteLine();

        if (companies.Count == 0)
        {
            ViewUtils.PrintMessage("Данных нет.");
        }
        else
        {
            foreach (var c in companies)
            {
                ViewUtils.PrintCompanyInfo(c);
                Console.WriteLine();
            }
        }

        Console.WriteLine("Нажмите Enter для продолжения...");
        Console.ReadLine();
    }

    private void ClearAllData()
    {
        ViewUtils.PrintHeader("Очистка всех данных");
        if (!ConsoleInput.Confirm("Вы уверены, что хотите удалить ВСЕ данные? (y/n): "))
        {
            ViewUtils.PrintMessage("Действие отменено.");
            Console.ReadLine();
            return;
        }

        // Разрываем связи
        foreach (var company in _context.Companies.ToList())
        {
            foreach (var emp in company.Employees)
                emp.Company = null;
            company.Employees.Clear();
        }
        _context.Companies.Clear();

        ViewUtils.PrintMessage("Все данные очищены.");
        Console.ReadLine();
    }
}
