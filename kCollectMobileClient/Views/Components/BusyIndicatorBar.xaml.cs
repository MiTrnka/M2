using kCollectMobileClient.Common;

namespace kCollectMobileClient.Views.Components;

public partial class BusyIndicatorBar : ContentView
{
    private const double TransitionLength = 50;
    private Task? showDelaying;
    private DateTime? showen;
    private CancellationTokenSource showDelayingCTS;

    public double RequestedBarHeight => TransitionLength;

    public BusyIndicatorBar()
    {
        InitializeComponent();
        showDelayingCTS = new();
    }

    public static readonly BindableProperty IsBusyProperty = BindableProperty.Create(nameof(IsBusy), typeof(bool), typeof(BusyIndicatorBar), default(bool), propertyChanged: IsBusyPropertyChanged);
    private static readonly BindableProperty IsShowingProperty = BindableProperty.Create(nameof(IsShowing), typeof(bool), typeof(BusyIndicatorBar), default(bool));
    public static readonly BindableProperty BusyTextProperty = BindableProperty.Create(nameof(BusyText), typeof(string), typeof(BusyIndicatorBar), default(string));

    private static void IsBusyPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is BusyIndicatorBar viewModel)
        {
            if ((bool)newValue)
            {
                if (viewModel.showDelaying != null) return;
                viewModel.showDelaying = Task.Run(async () =>
                {
                    try
                    {
                        await Task.Delay(Constants.BUSY_INDICATOR_SHOW_DELAY, viewModel.showDelayingCTS.Token);
                        if (!viewModel.showDelayingCTS.Token.IsCancellationRequested)
                        {
                            viewModel.showen = DateTime.Now;
                            viewModel.TranslationY = TransitionLength;
                            viewModel.IsShowing = true;
                            await viewModel.TranslateTo(0, 0);
                        }
                    }
                    catch (TaskCanceledException) { }
                }, viewModel.showDelayingCTS.Token);
            }
            else
            {
                viewModel.showDelayingCTS.Cancel();
                viewModel.showDelayingCTS = new CancellationTokenSource();
                viewModel.showDelaying = null;
                var waitToHide = Constants.BUSY_INDICATOR_HIDE_DELAY - (DateTime.Now - viewModel.showen);
                if (waitToHide.HasValue && waitToHide.Value > TimeSpan.Zero)
                {

                    Task.Run(async () =>
                    {
                        await Task.Delay(waitToHide.Value);
                        viewModel.showen = null;
                        await viewModel.TranslateTo(0, TransitionLength);
                        viewModel.IsShowing =  false;
                    });
                }
                else
                {
                    Task.Run(async () => {
                        viewModel.showen = null;
                        await viewModel.TranslateTo(0, TransitionLength);
                        viewModel.IsShowing = false;
                    });
                }
            }
        }
    }

    public bool IsBusy
    {
        get { return (bool)GetValue(IsBusyProperty); }
        set { SetValue(IsBusyProperty, value); }
    }

    public string BusyText
    {
        get { return (string)GetValue(BusyTextProperty); }
        set { SetValue(BusyTextProperty, value); }
    }

    public bool IsShowing
    {
        get { return (bool)GetValue(IsShowingProperty); }
        private set { SetValue(IsShowingProperty, value); }
    }
}