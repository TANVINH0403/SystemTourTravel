namespace SystemTourTravel.Modules.Auth.Domain.Accounts;

public enum AccountStatus : byte
{
    PendingVerification = 0,
    Active = 1,
    Locked = 2
}
