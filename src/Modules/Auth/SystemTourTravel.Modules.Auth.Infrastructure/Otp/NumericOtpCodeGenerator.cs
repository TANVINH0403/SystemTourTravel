using System.Security.Cryptography;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Otp;

namespace SystemTourTravel.Modules.Auth.Infrastructure.Otp;

public sealed class NumericOtpCodeGenerator : IOtpCodeGenerator
{
    public string Generate()
    {
        var value = RandomNumberGenerator.GetInt32(0, 1_000_000);
        return value.ToString("D6");
    }
}
