using Yugen.Common.Identity.Core.Features.Users.DTOs;
using Yugen.Common.Identity.Core.Features.Users.Services;

namespace Poc.Identity.Blazor.Components.Shared;

public partial class UserInfoCard
{
    private readonly IUserService _userService;

    public UserInfoCard(
        IUserService userService)
    {
        _userService = userService;
    }

    private UserDto UserProfile => _userService.UserProfileState;

    protected override void OnInitialized()
    {
        _userService.UserChanged += UserProfileState_OnChange;
    }

    public void Dispose()
    {
        _userService.UserChanged -= UserProfileState_OnChange;
    }

    private async void UserProfileState_OnChange(object? sender, UserDto userProfile)
    {
        await InvokeAsync(StateHasChanged);
    }
}
