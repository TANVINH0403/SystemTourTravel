namespace SystemTourTravel.Modules.Auth.Domain.Users;

public enum UserStatus : byte
{
    PendingVerification = 0,
    Active = 1,
    Locked = 2
}
