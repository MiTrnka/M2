using CommunityToolkit.Mvvm.Messaging;
using kCollectMobileClient.Messaging;
using System.Threading.Channels;

namespace kCollectMobileClient.Views.Components;

public partial class SignalRNotificationText : ContentView
{
    public static readonly BindableProperty IsTextVisibleProperty = BindableProperty.Create(nameof(IsTextVisible), typeof(bool), typeof(SignalRNotificationText), defaultValue: false);
    public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(SignalRNotificationText));

    private bool running = false;
    private Queue<string> notifications = new();

    public SignalRNotificationText()
	{
		InitializeComponent();
        WeakReferenceMessenger.Default.Register<SignalRUpdateMessage>(this, async (sender, msg) =>
        {
            var message = msg.Value;
            if (!string.IsNullOrEmpty(message) && !notifications.Contains(message) && !message.Equals(Text))
            {
                notifications.Enqueue(message);
            }
            await Notify();
        });
    }

    public bool IsTextVisible
    {
        get { return (bool)GetValue(IsTextVisibleProperty); }
        set { SetValue(IsTextVisibleProperty, value); }
    }

    public string Text
    {
        get { return (string)GetValue(TextProperty); }
        set { SetValue(TextProperty, value); }
    }

    private async Task Notify()
    {
        if (running) return;
        running = true;
        try
        {
            while (notifications.TryDequeue(out var text))
            {
                if (string.IsNullOrEmpty(text)) return;
                LabelStrip.Opacity = 0;
                IsTextVisible = true;
                Text = text;
                await AnimateLabelStrip();
                IsTextVisible = false;
                Text = string.Empty;
            }
        }
        finally
        {
            running = false;
        }
    }

    private async Task AnimateLabelStrip()
    {
        await LabelStrip.FadeTo(1);
        await Task.Delay(TimeSpan.FromSeconds(1));
        await LabelStrip.FadeTo(0.6, (uint)TimeSpan.FromSeconds(0.4).TotalMilliseconds);
        await LabelStrip.FadeTo(1, (uint)TimeSpan.FromSeconds(0.4).TotalMilliseconds);
        await Task.Delay(TimeSpan.FromSeconds(1));
        await LabelStrip.FadeTo(0);
    }
}