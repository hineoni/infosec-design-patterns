namespace patterns_infsec.Domain;

public static class ConsoleUserPrinter
{
    public static void Print(SecurityUser user)
    {
        Console.WriteLine($"Логин: {user.Login}");
        Console.WriteLine($"ФИО: {user.FullName}");
        Console.WriteLine($"Роль: {user.RoleTitle}");
        Console.WriteLine($"Допуск: {user.Clearance.ToDisplayName()}");
        Console.WriteLine($"Статус: {(user.IsBlocked ? "заблокирован" : "активен")}");
        Console.WriteLine($"Разрешения: {string.Join(", ", user.Permissions)}");
    }

    public static void PrintShortList(IReadOnlyList<SecurityUser> users)
    {
        for (var i = 0; i < users.Count; i++)
        {
            var user = users[i];
            Console.WriteLine(
                $"{i + 1}. {user.Login} - {user.FullName}, {user.RoleTitle}, допуск: {user.Clearance.ToDisplayName()}, {(user.IsBlocked ? "заблокирован" : "активен")}");
        }
    }
}
