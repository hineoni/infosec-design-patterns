namespace patterns_infsec.Domain;

public static class SecurityUserRepository
{
    private static readonly List<SecurityUser> Users =
    [
        new("ivan.sokolov", "Иван Соколов", "guest123", UserRoleProfiles.Get(UserRole.Guest)),
        new("maria.ivanova", "Мария Иванова", "employee123", UserRoleProfiles.Get(UserRole.Employee)),
        new("oleg.petrov", "Олег Петров", "security123", UserRoleProfiles.Get(UserRole.SecurityOfficer)),
        new("anna.smirnova", "Анна Смирнова", "admin123", UserRoleProfiles.Get(UserRole.SystemAdministrator)),
        new("viktor.orlov", "Виктор Орлов", "chief123", UserRoleProfiles.Get(UserRole.SecurityChief))
    ];

    static SecurityUserRepository()
    {
        Users[1].IsBlocked = true;
    }

    public static IReadOnlyList<SecurityUser> GetAll() => Users;

    public static SecurityUser? FindByLogin(string login) =>
        Users.FirstOrDefault(user => string.Equals(user.Login, login, StringComparison.OrdinalIgnoreCase));

    public static bool LoginExists(string login) => FindByLogin(login) is not null;

    public static bool Add(SecurityUser user)
    {
        if (LoginExists(user.Login))
        {
            return false;
        }

        Users.Add(user);
        return true;
    }
}
