namespace kCollectMobileClient.ViewModels.Base;

public class BooleanEventArgs : EventArgs {
    public bool NewValue { get; init; }
    public BooleanEventArgs(bool newValue) {
        NewValue = newValue;
    }
}
