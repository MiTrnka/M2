namespace kCollectMobileClient.Common;

internal static class MauiHelper
{
    public static void EnsureUIThread(Action action)
    {
        if (MainThread.IsMainThread) action.Invoke();
        else MainThread.BeginInvokeOnMainThread(action);
    }
}