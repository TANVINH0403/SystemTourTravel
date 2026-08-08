namespace SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;

public interface IOtpHasher
{
    string Hash(string otpCode);

    bool Verify(string otpCode, string codeHash);
}
