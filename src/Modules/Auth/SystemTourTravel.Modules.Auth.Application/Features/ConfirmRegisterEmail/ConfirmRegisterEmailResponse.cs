namespace SystemTourTravel.Modules.Auth.Application.Features.ConfirmRegisterEmail;

public sealed record ConfirmRegisterEmailResponse(Guid AccountId, string Email);
