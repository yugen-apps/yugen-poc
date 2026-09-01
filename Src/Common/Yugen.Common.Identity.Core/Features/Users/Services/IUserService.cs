using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Identity.Core.Features.Users.DTOs;
using Yugen.Common.Identity.Domain.Entities;

namespace Yugen.Common.Identity.Core.Features.Users.Services;

public interface IUserService
{
    UserDto UserProfileState { get; }

    event EventHandler<UserDto>? UserChanged;

    Task EnsureInitializedAsync(Guid? userId, CancellationToken cancellationToken = default);

    Task<List<ApplicationUser>> LoadUsersFromDatabaseAsync(CancellationToken cancellationToken = default);
}