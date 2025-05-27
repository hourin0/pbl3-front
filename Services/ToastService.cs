using System;
using static pbl3_front.Components.Toast;

namespace pbl3_front.Services;

public class ToastService
{
    public event Action<string, string, ToastType>? OnShow;

    public void ShowSuccess(string title, string message)
    {
        OnShow?.Invoke(title, message, ToastType.Success);
    }

    public void ShowError(string title, string message)
    {
        OnShow?.Invoke(title, message, ToastType.Error);
    }

    public void ShowWarning(string title, string message)
    {
        OnShow?.Invoke(title, message, ToastType.Warning);
    }

    public void ShowInfo(string title, string message)
    {
        OnShow?.Invoke(title, message, ToastType.Info);
    }
}
