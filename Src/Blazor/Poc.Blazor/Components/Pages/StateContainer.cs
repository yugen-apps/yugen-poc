using System;

namespace Poc.Blazor.Components.Pages;

public class StateContainer
{
    private string? savedState;

    public string SavedState
    {
        get => savedState ?? string.Empty;
        set
        {
            savedState = value;
            NotifyStateChanged();
        }
    }

    public event Action? OnChange;

    private void NotifyStateChanged() => OnChange?.Invoke();
}