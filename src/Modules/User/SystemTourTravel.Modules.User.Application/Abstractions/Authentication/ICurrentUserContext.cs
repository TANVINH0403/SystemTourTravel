namespace SystemTourTravel.Modules.User.Application.Abstractions.Authentication;

/// <summary>Danh tính từ principal đã xác thực; không đọc account qua module Auth.</summary>
public interface ICurrentUserContext
{
    Guid? AccountId { get; }
}
