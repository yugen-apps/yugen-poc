using System;

namespace Poc.Blazor.Components.Pages;

public partial class StateContainerPage
{
    private readonly StateContainer _stateContainer;

    public StateContainerPage(StateContainer stateContainer)
    {
        _stateContainer = stateContainer;
    }

    protected override void OnInitialized()
    {
        _stateContainer.OnChange += StateHasChanged;
    }

    private void ChangePropertyValue()
    {
        _stateContainer.SavedState = $"New: {DateTime.Now}";
    }

    public void Dispose()
    {
        _stateContainer.OnChange -= StateHasChanged;
    }
}