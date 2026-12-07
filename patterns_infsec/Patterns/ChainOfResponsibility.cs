using patterns_infsec.Domain;

namespace patterns_infsec.Patterns;

public static class ChainOfResponsibility
{
    public static void Run()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Chain of Responsibility: проверка входа");
            Console.WriteLine("=======================================");
            Console.WriteLine("1. Попробовать войти");
            Console.WriteLine("2. Показать пользователей");
            Console.WriteLine("3. Запустить готовые сценарии");
            Console.WriteLine("0. Назад");
            Console.WriteLine();
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    TryLogin();
                    break;
                case "2":
                    ShowUsers();
                    break;
                case "3":
                    RunPreparedScenarios();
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

    private static void TryLogin()
    {
        Console.Write("Логин: ");
        var login = Console.ReadLine() ?? string.Empty;

        Console.Write("Пароль: ");
        var password = Console.ReadLine() ?? string.Empty;

        CheckLogin(new LoginRequest(login, password));
    }

    private static void RunPreparedScenarios()
    {
        var scenarios = new[]
        {
            new LoginRequest("ivan.sokolov", "guest123"),
            new LoginRequest("ivan.sokolov", "wrong123"),
            new LoginRequest("unknown.user", "guest123"),
            new LoginRequest("maria.ivanova", "employee123"),
            new LoginRequest("viktor.orlov", "chief123")
        };

        foreach (var scenario in scenarios)
        {
            Console.WriteLine();
            Console.WriteLine($"Сценарий: логин={scenario.Login}, пароль={scenario.Password}");
            CheckLogin(scenario);
        }
    }

    private static void CheckLogin(LoginRequest request)
    {
        var context = new LoginContext(request);

        var chain = new UserExistsHandler();
        chain
            .SetNext(new PasswordHandler())
            .SetNext(new AccountStatusHandler())
            .SetNext(new AccessGrantedHandler());

        Console.WriteLine();
        chain.Handle(context);
    }

    private static void ShowUsers()
    {
        Console.WriteLine();
        Console.WriteLine("Пользователи из общего хранилища:");
        ConsoleUserPrinter.PrintShortList(SecurityUserRepository.GetAll());
    }

    private static void WaitForEnter()
    {
        Console.WriteLine();
        Console.Write("Нажмите Enter, чтобы продолжить...");
        Console.ReadLine();
    }
}

public sealed record LoginRequest(string Login, string Password);

public sealed class LoginContext(LoginRequest request)
{
    public LoginRequest Request { get; } = request;
    public SecurityUser? User { get; set; }
}

// Handler: базовый обработчик знает только о следующем звене цепочки.
public abstract class LoginCheckHandler
{
    private LoginCheckHandler? _next;

    public LoginCheckHandler SetNext(LoginCheckHandler next)
    {
        _next = next;
        return next;
    }

    public void Handle(LoginContext context)
    {
        if (!Check(context))
        {
            return;
        }

        _next?.Handle(context);
    }

    protected abstract bool Check(LoginContext context);
}

public sealed class UserExistsHandler : LoginCheckHandler
{
    protected override bool Check(LoginContext context)
    {
        Console.WriteLine("Проверка 1: существует ли пользователь.");
        context.User = SecurityUserRepository.FindByLogin(context.Request.Login);

        if (context.User is not null)
        {
            return true;
        }

        Console.WriteLine("Вход запрещен: пользователь не найден.");
        return false;
    }
}

public sealed class PasswordHandler : LoginCheckHandler
{
    protected override bool Check(LoginContext context)
    {
        Console.WriteLine("Проверка 2: верный ли пароль.");

        if (context.User?.Password == context.Request.Password)
        {
            return true;
        }

        Console.WriteLine("Вход запрещен: неверный пароль.");
        return false;
    }
}

public sealed class AccountStatusHandler : LoginCheckHandler
{
    protected override bool Check(LoginContext context)
    {
        Console.WriteLine("Проверка 3: не заблокирована ли учетная запись.");

        if (context.User?.IsBlocked == false)
        {
            return true;
        }

        Console.WriteLine("Вход запрещен: учетная запись заблокирована.");
        return false;
    }
}

public sealed class AccessGrantedHandler : LoginCheckHandler
{
    protected override bool Check(LoginContext context)
    {
        Console.WriteLine($"Вход разрешен: {context.User!.FullName}, роль: {context.User.RoleTitle}.");
        return true;
    }
}
