namespace patterns_infsec.Domain;

public static class UserManagement
{
    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Управление пользователями");
            Console.WriteLine("=========================");
            Console.WriteLine("1. Показать пользователей");
            Console.WriteLine("2. Изменить ФИО");
            Console.WriteLine("3. Изменить пароль");
            Console.WriteLine("4. Изменить роль и уровень допуска");
            Console.WriteLine("5. Заблокировать или разблокировать");
            Console.WriteLine("0. Назад");
            Console.WriteLine();
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowUsers();
                    break;
                case "2":
                    ChangeFullName();
                    break;
                case "3":
                    ChangePassword();
                    break;
                case "4":
                    ChangeRole();
                    break;
                case "5":
                    ToggleBlock();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неизвестный пункт меню.");
                    break;
            }

            WaitForEnter();
        }
    }

    private static void ShowUsers()
    {
        Console.WriteLine();
        foreach (var user in SecurityUserRepository.GetAll())
        {
            ConsoleUserPrinter.Print(user);
            Console.WriteLine();
        }
    }

    private static void ChangeFullName()
    {
        var user = ConsoleSelectors.SelectUser();
        if (user is null)
        {
            return;
        }

        Console.Write("Новое ФИО: ");
        var fullName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(fullName))
        {
            Console.WriteLine("ФИО не может быть пустым.");
            return;
        }

        user.FullName = fullName.Trim();
        Console.WriteLine("ФИО изменено.");
    }

    private static void ChangePassword()
    {
        var user = ConsoleSelectors.SelectUser();
        if (user is null)
        {
            return;
        }

        Console.Write("Новый пароль: ");
        var password = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Пароль не может быть пустым.");
            return;
        }

        user.Password = password;
        Console.WriteLine("Пароль изменен.");
    }

    private static void ChangeRole()
    {
        var user = ConsoleSelectors.SelectUser();
        if (user is null)
        {
            return;
        }

        var role = ConsoleSelectors.SelectRole();
        if (role is null)
        {
            return;
        }

        user.ApplyRole(UserRoleProfiles.Get(role.Value));
        Console.WriteLine("Роль и уровень допуска изменены.");
    }

    private static void ToggleBlock()
    {
        var user = ConsoleSelectors.SelectUser();
        if (user is null)
        {
            return;
        }

        user.IsBlocked = !user.IsBlocked;
        Console.WriteLine(user.IsBlocked ? "Пользователь заблокирован." : "Пользователь разблокирован.");
    }

    private static void WaitForEnter()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter, чтобы продолжить...");
        Console.ReadLine();
    }
}
