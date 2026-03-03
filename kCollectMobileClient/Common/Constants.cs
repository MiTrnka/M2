namespace kCollectMobileClient.Common;

internal static class Constants
{
    public const string DATE_FORMAT = "d";
    public const string TIME_FORMAT = "HH:mm:ss";
    public const string RADIO_BUTTON_DEFAULT_GROUP = nameof(RADIO_BUTTON_DEFAULT_GROUP);
    public static readonly TimeSpan BUSY_INDICATOR_SHOW_DELAY = TimeSpan.FromMilliseconds(400);
    public static readonly TimeSpan BUSY_INDICATOR_HIDE_DELAY = TimeSpan.FromMilliseconds(400);
    public static readonly TimeSpan MULTIPLE_CLICK_CONFIRM_TIMESPAN = TimeSpan.FromSeconds(2);
}
