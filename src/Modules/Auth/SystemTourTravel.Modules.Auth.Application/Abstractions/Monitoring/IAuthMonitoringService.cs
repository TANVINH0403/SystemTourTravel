namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Monitoring;

public interface IAuthMonitoringService
{
    void RecordLoginFailure(string? email, string reason);

    void RecordSuspiciousLogin(string? email, string reason);

    void RecordOtpRequested(string email, string purpose);
}
