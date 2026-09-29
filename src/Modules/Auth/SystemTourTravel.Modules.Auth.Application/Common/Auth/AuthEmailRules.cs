namespace SystemTourTravel.Modules.Auth.Application.Common.Auth;

public static class AuthEmailRules
{
    public const string CustomerDomain = "@gmail.com";
    public const string StaffDomain = "@staff.tourtravel";
    public const string OwnerDomain = "@owner.tourtravel";
    public const string AdminDomain = "@admin.tourtravel";

    public static bool IsCustomerEmail(string email)
    {
        return HasDomain(email, CustomerDomain);
    }

    public static bool IsStaffEmail(string email)
    {
        return HasDomain(email, StaffDomain);
    }

    public static bool IsOwnerEmail(string email)
    {
        return HasDomain(email, OwnerDomain);
    }

    public static bool IsAllowedLoginEmail(string email)
    {
        return IsCustomerEmail(email)
            || IsStaffEmail(email)
            || IsOwnerEmail(email)
            || IsAdminEmail(email);
    }

    public static bool IsAdminEmail(string email)
    {
        return HasDomain(email, AdminDomain);
    }

    private static bool HasDomain(string email, string domain)
    {
        return email.Trim().EndsWith(domain, StringComparison.OrdinalIgnoreCase);
    }
}
