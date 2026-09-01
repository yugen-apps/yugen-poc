using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Yugen.Common.Identity.Core.Features.Users.DTOs;
using Yugen.Common.Identity.Core.Features.Users.Mappers;
using Yugen.Common.Identity.Domain.Entities;

namespace Yugen.Common.Identity.Core.Features.Users.Services;

public class UserService : IUserService
{
    //private readonly ProtectedLocalStorage _protectedLocalStorage;
    //private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<UserService> _logger;

    public UserService(
        UserManager<ApplicationUser> userManager,
        ILogger<UserService> logger)
    {
        _userManager = userManager;
        _logger = logger;
    }

    public UserDto UserProfileState { get; private set; } = new();

    public event EventHandler<UserDto>? UserChanged;

    public async Task EnsureInitializedAsync(Guid? userId, CancellationToken cancellationToken = default)
    {
        //var tenantId = await GetTenantIdAsync();
        //UserProfileState.Tenant = UserProfileState.AvailableTenants.FirstOrDefault(x => x.Id == tenantId) ??
        //                          UserProfileState.AvailableTenants.FirstOrDefault(x => x.Id == applicationUser.TenantId) ??
        //                          UserProfileState.AvailableTenants.FirstOrDefault();
        //await SetTenantIdAsync(UserProfileState.Tenant?.Id);

        try
        {
            var applicationUser = await LoadUserProfileFromDatabaseAsync(userId, cancellationToken);
            var newUserProfileState = applicationUser?.ToUserDto() ?? new();
            SetInternal(newUserProfileState);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to initialize user profile for {UserId}", userId);
            throw;
        }
    }

    private void SetInternal(UserDto newUserProfileState)
    {
        if (UserProfileState != newUserProfileState)
        {
            UserProfileState = newUserProfileState;
            UserChanged?.Invoke(this, newUserProfileState);
        }
    }

    private async Task<ApplicationUser?> LoadUserProfileFromDatabaseAsync(Guid? userId, CancellationToken cancellationToken = default)
    {
        return await _userManager.Users
            .Where(x => x.Id == userId)
            .Include(x => x.TenantUsers)
                .ThenInclude(x => x.Tenant)
            .Include(u => u.UserRoles)
                .ThenInclude(u => u.Role)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<ApplicationUser>> LoadUsersFromDatabaseAsync(CancellationToken cancellationToken = default)
    {
        return await _userManager.Users
            .Include(u => u.TenantUsers)
                .ThenInclude(u => u.Tenant)
            .Include(u => u.UserRoles)
                .ThenInclude(u => u.Role)
            .Include(u => u.UserClaims)
            .ToListAsync(cancellationToken);
    }

    //private async Task<ApplicationUserDto?> LoadUserProfileFromDatabaseAsync(string userId, CancellationToken cancellationToken = default)
    //{
    //    var cacheKey = UserCacheKeys.GetCacheKey(userId, UserCacheType.Application);
    //    return await _fusionCache.GetOrSetAsync(
    //        cacheKey,
    //        async _ =>
    //        {
    //            using var scope = _scopeFactory.CreateScope();
    //            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    //            return await userManager.Users
    //                .Where(x => x.Id == userId)
    //                .Include(x => x.UserRoles).ThenInclude(x => x.Role)
    //                .ProjectToType<ApplicationUserDto>(_typeAdapterConfig)
    //                .FirstOrDefaultAsync(cancellationToken);
    //        },
    //        TimeSpan.FromSeconds(CacheRefreshSeconds));
    //}

    //private async Task SetTenantIdAsync(Guid? tenantId)
    //{
    //    if (tenantId == null)
    //    {
    //        return;
    //    }

    //    await _protectedLocalStorage.SetAsync(nameof(UserDto.Tenant), tenantId);
    //}

    //private async Task<Guid?> GetTenantIdAsync()
    //{
    //    var result = await _protectedLocalStorage.GetAsync<Guid>(nameof(UserDto.Tenant));
    //    return result.Success ? result.Value : null;
    //}
}