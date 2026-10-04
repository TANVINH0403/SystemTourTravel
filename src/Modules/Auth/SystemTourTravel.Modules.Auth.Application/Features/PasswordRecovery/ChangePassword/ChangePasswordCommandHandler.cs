using SystemTourTravel.Modules.Auth.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.PasswordRecovery.ChangePassword;

public sealed class ChangePasswordCommandHandler(
    IAccountRepository accountRepository,
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IRefreshTokenRepository refreshTokenRepository)
    : IRequestHandler<ChangePasswordCommand, Result>
{
    public async Task<Result> Handle(
        ChangePasswordCommand command,
        CancellationToken cancellationToken)
    {
        var account = await accountRepository.GetByIdAsync(command.AccountId, cancellationToken);

        if (account is null)
        {
            return Result.Failure("AccountNotFound", "Account was not found.");
        }

        if (string.IsNullOrWhiteSpace(account.PasswordHash)
            || !passwordHasher.Verify(command.CurrentPassword, account.PasswordHash))
        {
            return Result.Failure("InvalidCurrentPassword", "Current password is incorrect.");
        }

        var utcNow = DateTime.UtcNow;
        account.ChangePassword(passwordHasher.Hash(command.NewPassword), utcNow);
        var activeTokens = await refreshTokenRepository.GetActiveByAccountIdAsync(account.Id, utcNow, cancellationToken);
        foreach (var token in activeTokens)
        {
            token.Revoke(utcNow);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
