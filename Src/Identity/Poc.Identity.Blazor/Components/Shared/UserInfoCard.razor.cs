using Yugen.Common.Identity.Core.Features.Users.Services;
using Yugen.Common.Identity.Core.Features.Users.States;

namespace Poc.Identity.Blazor.Components.Shared;

public partial class UserInfoCard
{
    private readonly IUserService _userService;
    private readonly UserState _userState;

    public UserInfoCard(
        IUserService userService,
        UserState userState)
    {
        _userService = userService;
        _userState = userState;
    }

    protected override void OnInitialized()
    {
        _userService.UserChanged += UserProfileState_OnChange;
    }

    public void Dispose()
    {
        _userService.UserChanged -= UserProfileState_OnChange;
    }

    private async void UserProfileState_OnChange(object? sender, UserState userState)
    {
        await InvokeAsync(StateHasChanged);
    }
}
