using System.Security.Cryptography;
using System.Text;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Otp;

public sealed class Sha256OtpHasher : IOtpHasher
{
    public string Hash(string otpCode)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(otpCode));
        return Convert.ToHexString(bytes);
    }

    public bool Verify(string otpCode, string codeHash)
    {
        return string.Equals(Hash(otpCode), codeHash, StringComparison.OrdinalIgnoreCase);
    }
}
