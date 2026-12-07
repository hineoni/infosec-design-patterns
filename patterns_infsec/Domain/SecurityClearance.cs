namespace patterns_infsec.Domain;

public enum SecurityClearance
{
    Open = 0,
    InternalUse = 1,
    Secret = 2,
    TopSecret = 3,
    SpecialImportance = 4
}

public static class SecurityClearanceExtensions
{
    public static string ToDisplayName(this SecurityClearance clearance) => clearance switch
    {
        SecurityClearance.Open => "Открыто",
        SecurityClearance.InternalUse => "Для служебного пользования",
        SecurityClearance.Secret => "Секретно",
        SecurityClearance.TopSecret => "Совершенно секретно",
        SecurityClearance.SpecialImportance => "Особой важности",
        _ => "Неизвестный гриф"
    };
}
