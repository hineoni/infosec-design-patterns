namespace patterns_infsec.Domain;

public enum UserRole
{
    Guest = 1,
    Employee = 2,
    SecurityOfficer = 3,
    SystemAdministrator = 4,
    SecurityChief = 5
}

public sealed record UserRoleProfile(
    UserRole Role,
    string Title,
    SecurityClearance Clearance,
    IReadOnlyCollection<string> Permissions);

public static class UserRoleProfiles
{
    private static readonly IReadOnlyDictionary<UserRole, UserRoleProfile> Profiles =
        new Dictionary<UserRole, UserRoleProfile>
        {
            [UserRole.Guest] = new(
                UserRole.Guest,
                "Гость",
                SecurityClearance.Open,
                ["Просмотр открытых материалов"]),
            [UserRole.Employee] = new(
                UserRole.Employee,
                "Штатный сотрудник",
                SecurityClearance.InternalUse,
                ["Просмотр служебных документов", "Создание заявок"]),
            [UserRole.SecurityOfficer] = new(
                UserRole.SecurityOfficer,
                "Специалист по ИБ",
                SecurityClearance.Secret,
                ["Аудит событий", "Работа с секретными отчетами"]),
            [UserRole.SystemAdministrator] = new(
                UserRole.SystemAdministrator,
                "Системный администратор",
                SecurityClearance.TopSecret,
                ["Управление учетными записями", "Настройка политик доступа"]),
            [UserRole.SecurityChief] = new(
                UserRole.SecurityChief,
                "Руководитель службы ИБ",
                SecurityClearance.SpecialImportance,
                ["Утверждение политик ИБ", "Доступ к материалам особой важности"])
        };

    public static UserRoleProfile Get(UserRole role) => Profiles[role];

    public static IReadOnlyCollection<UserRoleProfile> All => Profiles.Values.ToArray();
}
