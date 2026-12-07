namespace patterns_infsec.Domain;

public static class ConsoleSelectors
{
    public static SecurityUser? SelectUser()
    {
        var users = SecurityUserRepository.GetAll();

        Console.WriteLine();
        Console.WriteLine("Пользователи:");
        ConsoleUserPrinter.PrintShortList(users);
        Console.Write("Введите номер пользователя: ");

        if (!int.TryParse(Console.ReadLine(), out var number) || number < 1 || number > users.Count)
        {
            Console.WriteLine("Некорректный номер пользователя.");
            return null;
        }

        return users[number - 1];
    }

    public static UserRole? SelectRole()
    {
        var profiles = UserRoleProfiles.All.ToArray();

        Console.WriteLine();
        Console.WriteLine("Роли:");
        for (var i = 0; i < profiles.Length; i++)
        {
            var profile = profiles[i];
            Console.WriteLine($"{i + 1}. {profile.Title} - допуск: {profile.Clearance.ToDisplayName()}");
        }

        Console.Write("Введите номер роли: ");
        if (!int.TryParse(Console.ReadLine(), out var number) || number < 1 || number > profiles.Length)
        {
            Console.WriteLine("Некорректный номер роли.");
            return null;
        }

        return profiles[number - 1].Role;
    }
}
