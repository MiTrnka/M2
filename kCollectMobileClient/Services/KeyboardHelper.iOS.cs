using kCollectMobileClient.Services.Interface;
using UIKit;

namespace kCollectMobileClient.Services;

public partial class KeyboardHelper : IKeyboardHelper
{
    public void HideKeyboard()
    {
        UIApplication.SharedApplication?.KeyWindow?.EndEditing(true);
    }
}