namespace patterns_infsec.Domain;

public sealed class SecurityUser
{
    public SecurityUser(string login, string fullName, string password, UserRoleProfile roleProfile)
    {
        Login = login;
        FullName = fullName;
        Password = password;
        ApplyRole(roleProfile);
    }

    public string Login { get; }
    public string FullName { get; set; }
    public string Password { get; set; }
    public UserRole Role { get; private set; }
    public string RoleTitle { get; private set; } = string.Empty;
    public SecurityClearance Clearance { get; private set; }
    public IReadOnlyCollection<string> Permissions { get; private set; } = [];
    public bool IsBlocked { get; set; }

    public void ApplyRole(UserRoleProfile profile)
    {
        Role = profile.Role;
        RoleTitle = profile.Title;
        Clearance = profile.Clearance;
        Permissions = profile.Permissions;
    }
}
