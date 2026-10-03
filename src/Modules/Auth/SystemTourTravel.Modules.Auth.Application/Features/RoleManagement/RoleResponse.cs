using FluentValidation;
using MediatR;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Persistence;
using SystemTourTravel.Modules.Auth.Domain.Accounts;

namespace SystemTourTravel.Modules.Auth.Application.Features.RoleManagement;

public sealed record RoleResponse(
    int Id,
    string Code,
    string RoleName,
    string? Description,
    bool IsActive,
    bool IsSystem,
    IReadOnlyCollection<string> Permissions);
