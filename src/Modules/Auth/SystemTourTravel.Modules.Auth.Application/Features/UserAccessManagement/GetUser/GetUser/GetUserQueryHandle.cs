using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemTourTravel.BuildingBlocks.Results;
using SystemTourTravel.Modules.Auth.Application.Abstractions.AccessControl;
using SystemTourTravel.Modules.Auth.Application.Abstractions.Users;

namespace SystemTourTravel.Modules.Auth.Application.Features.UserAccessManagement.GetUser.GetUser
{
    public sealed class GetUsersQueryHandler(
    IUserRepository userRepository,
    IUserRoleRepository userRoleRepository,
    IUserPermissionRepository userPermissionRepository)
    : IRequestHandler<GetUsersQuery, Result<IReadOnlyCollection<AuthUserResponse>>>
    {
        public async Task<Result<IReadOnlyCollection<AuthUserResponse>>> Handle(
            GetUsersQuery query,
            CancellationToken cancellationToken)
        {
            var users = await userRepository.GetUsersAsync(query.Search, query.Status, cancellationToken);
            var roleCodeFilter = query.RoleCode?.Trim().ToUpperInvariant();
            var responses = new List<AuthUserResponse>();

            foreach (var user in users)
            {
                var response = await AuthUserResponseFactory.CreateAsync(
                    user,
                    userRoleRepository,
                    userPermissionRepository,
                    cancellationToken);

                if (!string.IsNullOrWhiteSpace(roleCodeFilter)
                    && !response.Roles.Contains(roleCodeFilter, StringComparer.OrdinalIgnoreCase))
                {
                    continue;
                }

                responses.Add(response);
            }

            return Result<IReadOnlyCollection<AuthUserResponse>>.Success(responses);
        }
    }
}
