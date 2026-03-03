using Android.Content;
using Android.Views.InputMethods;
using kCollectMobileClient.Services.Interface;

namespace kCollectMobileClient.Services;

public partial class KeyboardHelper : IKeyboardHelper
{
    public void HideKeyboard()
    {
        var context = Android.App.Application.Context;
        var inputMethodManager = context.GetSystemService(Context.InputMethodService) as InputMethodManager;
        if (inputMethodManager != null)
        {
            var activity = Platform.CurrentActivity;
            var token = activity?.CurrentFocus?.WindowToken;
            inputMethodManager.HideSoftInputFromWindow(token, HideSoftInputFlags.None);
            activity?.Window?.DecorView.ClearFocus();
        }

    }
}