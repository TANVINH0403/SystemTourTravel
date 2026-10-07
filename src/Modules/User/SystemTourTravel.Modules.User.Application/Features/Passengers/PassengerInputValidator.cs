using SystemTourTravel.Modules.User.Application.Passengers;
using SystemTourTravel.Modules.User.Domain.Passengers;

namespace SystemTourTravel.Modules.User.Application.Features.Passengers;

public sealed class PassengerInputValidator : AbstractValidator<PassengerInput>
{
    public PassengerInputValidator()
    {
        RuleFor(input => input.FullName)
            .NotEmpty()
            .MaximumLength(Passenger.FullNameMaxLength);

        RuleFor(input => input.DateOfBirth)
            .Must(date => date is null || date.Value <= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth cannot be in the future.");

        RuleFor(input => input.Gender)
            .Must(gender => gender is null or <= 2)
            .WithMessage("Gender must be 0, 1, 2 or null.");

        RuleFor(input => input.IdentityNumber)
            .MaximumLength(Passenger.IdentityNumberMaxLength)
            .Must(BeNullEmptyOrAscii)
            .WithMessage("Identity number must contain ASCII characters only.");

        RuleFor(input => input.PhoneNumber)
            .MaximumLength(Passenger.PhoneNumberMaxLength)
            .Must(BeNullEmptyOrAscii)
            .WithMessage("Phone number must contain ASCII characters only.");

        RuleFor(input => input.Relationship)
            .MaximumLength(Passenger.RelationshipMaxLength);
    }

    private static bool BeNullEmptyOrAscii(string? value)
    {
        return string.IsNullOrWhiteSpace(value) || value.Trim().All(character => character <= 127);
    }
}
