using patterns_infsec.Domain;

namespace patterns_infsec.Patterns;

public static class FactoryMethod
{
    private static readonly Dictionary<string, UserCreator> Creators = new()
    {
        ["1"] = new GuestCreator(),
        ["2"] = new EmployeeCreator(),
        ["3"] = new SecurityOfficerCreator(),
        ["4"] = new SystemAdministratorCreator(),
        ["5"] = new SecurityChiefCreator()
    };

    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Factory Method: создание пользователей");
            Console.WriteLine("======================================");
            Console.WriteLine("1. Создать гостя");
            Console.WriteLine("2. Создать штатного сотрудника");
            Console.WriteLine("3. Создать специалиста по ИБ");
            Console.WriteLine("4. Создать системного администратора");
            Console.WriteLine("5. Создать руководителя службы ИБ");
            Console.WriteLine("6. Показать всех пользователей");
            Console.WriteLine("0. Назад");
            Console.WriteLine();
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine();

            if (choice == "0")
            {
                return;
            }

            if (choice == "6")
            {
                ShowUsers();
                WaitForEnter();
                continue;
            }

            if (!Creators.TryGetValue(choice ?? string.Empty, out var creator))
            {
                Console.WriteLine("Неизвестный пункт меню.");
                WaitForEnter();
                continue;
            }

            CreateUser(creator);
            WaitForEnter();
        }
    }

    private static void CreateUser(UserCreator creator)
    {
        Console.Write("Логин: ");
        var login = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(login))
        {
            Console.WriteLine("Логин не может быть пустым.");
            return;
        }

        if (SecurityUserRepository.LoginExists(login.Trim()))
        {
            Console.WriteLine("Пользователь с таким логином уже существует.");
            return;
        }

        Console.Write("ФИО: ");
        var fullName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(fullName))
        {
            Console.WriteLine("ФИО не может быть пустым.");
            return;
        }

        Console.Write("Пароль: ");
        var password = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Пароль не может быть пустым.");
            return;
        }

        var user = creator.RegisterUser(login.Trim(), fullName.Trim(), password);
        SecurityUserRepository.Add(user);

        Console.WriteLine();
        Console.WriteLine("Пользователь создан и сохранен в общем хранилище:");
        ConsoleUserPrinter.Print(user);
    }

    private static void ShowUsers()
    {
        Console.WriteLine();
        Console.WriteLine("Пользователи общего хранилища:");
        ConsoleUserPrinter.PrintShortList(SecurityUserRepository.GetAll());
    }

    private static void WaitForEnter()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter, чтобы продолжить...");
        Console.ReadLine();
    }
}

// Product: фабричный метод создает общий доменный объект пользователя.
public abstract class UserCreator
{
    public SecurityUser RegisterUser(string login, string fullName, string password)
    {
        var user = CreateUser(login, fullName, password);
        Console.WriteLine();
        Console.WriteLine($"Factory Method создал пользователя с ролью \"{user.RoleTitle}\".");
        return user;
    }

    protected abstract SecurityUser CreateUser(string login, string fullName, string password);
}

public sealed class GuestCreator : UserCreator
{
    protected override SecurityUser CreateUser(string login, string fullName, string password) =>
        new(login, fullName, password, UserRoleProfiles.Get(UserRole.Guest));
}

public sealed class EmployeeCreator : UserCreator
{
    protected override SecurityUser CreateUser(string login, string fullName, string password) =>
        new(login, fullName, password, UserRoleProfiles.Get(UserRole.Employee));
}

public sealed class SecurityOfficerCreator : UserCreator
{
    protected override SecurityUser CreateUser(string login, string fullName, string password) =>
        new(login, fullName, password, UserRoleProfiles.Get(UserRole.SecurityOfficer));
}

public sealed class SystemAdministratorCreator : UserCreator
{
    protected override SecurityUser CreateUser(string login, string fullName, string password) =>
        new(login, fullName, password, UserRoleProfiles.Get(UserRole.SystemAdministrator));
}

public sealed class SecurityChiefCreator : UserCreator
{
    protected override SecurityUser CreateUser(string login, string fullName, string password) =>
        new(login, fullName, password, UserRoleProfiles.Get(UserRole.SecurityChief));
}
