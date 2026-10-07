using SystemTourTravel.Modules.User.Application.Abstractions.Authentication;
using SystemTourTravel.Modules.User.Application.Abstractions.Profiles;
using SystemTourTravel.Modules.User.Application.Profiles;
using SystemTourTravel.Modules.User.Domain.Profiles;

namespace SystemTourTravel.Modules.User.Application.Features.Profile;

public sealed record UpdateMyProfileCommand(
    string FullName,
    DateOnly? DateOfBirth,
    string? AvatarUrl,
    byte? Gender,
    string? Address,
    string? IdentityNumber) : IRequest<Result<UpdateMyProfileResponse>>;

public sealed record UpdateMyProfileResponse(bool Created, CustomerProfileResponse Profile);

public sealed class UpdateMyProfileCommandValidator : AbstractValidator<UpdateMyProfileCommand>
{
    public UpdateMyProfileCommandValidator()
    {
        RuleFor(command => command.FullName)
            .NotEmpty()
            .MaximumLength(CustomerProfile.FullNameMaxLength);

        RuleFor(command => command.DateOfBirth)
            .Must(date => date is null || date.Value <= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth cannot be in the future.");

        RuleFor(command => command.AvatarUrl)
            .MaximumLength(CustomerProfile.AvatarUrlMaxLength)
            .Must(BeNullEmptyOrHttpsUrl)
            .WithMessage("Avatar URL must be an absolute HTTPS URL.");

        RuleFor(command => command.Gender)
            .Must(gender => gender is null or <= 2)
            .WithMessage("Gender must be 0, 1, 2 or null.");

        RuleFor(command => command.Address)
            .MaximumLength(CustomerProfile.AddressMaxLength);

        RuleFor(command => command.IdentityNumber)
            .MaximumLength(CustomerProfile.IdentityNumberMaxLength)
            .Must(BeNullEmptyOrAscii)
            .WithMessage("Identity number must contain ASCII characters only.");
    }

    private static bool BeNullEmptyOrHttpsUrl(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return true;
        }

        return Uri.TryCreate(value.Trim(), UriKind.Absolute, out var uri)
            && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
            && !string.IsNullOrWhiteSpace(uri.Host);
    }

    private static bool BeNullEmptyOrAscii(string? value)
    {
        return string.IsNullOrWhiteSpace(value) || value.Trim().All(character => character <= 127);
    }
}

public sealed class UpdateMyProfileCommandHandler(
    ICurrentUserContext currentUserContext,
    ICustomerProfileWriter profileWriter)
    : IRequestHandler<UpdateMyProfileCommand, Result<UpdateMyProfileResponse>>
{
    public async Task<Result<UpdateMyProfileResponse>> Handle(
        UpdateMyProfileCommand command,
        CancellationToken cancellationToken)
    {
        if (currentUserContext.AccountId is not { } userId)
        {
            return Result<UpdateMyProfileResponse>.Failure(
                "CurrentUserUnavailable",
                "The current authenticated user is unavailable.");
        }

        var input = new CustomerProfileInput(
            command.FullName,
            command.DateOfBirth,
            command.AvatarUrl,
            command.Gender,
            command.Address,
            command.IdentityNumber);

        var writeResult = await profileWriter.UpsertAsync(
            userId,
            input,
            DateOnly.FromDateTime(DateTime.UtcNow),
            cancellationToken);

        if (writeResult.Status == CustomerProfileWriteStatus.IdentityNumberConflict)
        {
            return Result<UpdateMyProfileResponse>.Failure(
                "IdentityNumberAlreadyExists",
                "Identity number is already in use.");
        }

        var profile = writeResult.Profile
            ?? throw new InvalidOperationException("A successful profile write must return the saved profile.");

        return Result<UpdateMyProfileResponse>.Success(
            new UpdateMyProfileResponse(
                writeResult.Status == CustomerProfileWriteStatus.Created,
                profile));
    }
}
