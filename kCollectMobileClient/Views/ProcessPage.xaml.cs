using kCollectMobileClient.Objects.VisualContainers;
using kCollectMobileClient.ViewModels;
using Kodys.Maui.BarcodeScanning;

namespace kCollectMobileClient.Views;

public partial class ProcessPage : ContentPage
{
    public ProcessPage()
    {
        InitializeComponent();
    }

    public ProcessPage(ProcessViewModel viewModel) : this()
    {
        this.SetViewModel(viewModel);
        viewModel.FocusVisualItem += FocusCollectionVisualItem;
    }

    public void FocusCollectionVisualItem(BindableVisualPart visualPart)
    {
        if (visualPart is not null)
        {
            CollView
            .GetVisualTreeDescendants()
            .OfType<IView>()
            .FirstOrDefault(e => e.AutomationId is not null && e.AutomationId.Equals(visualPart.Id))?
                .Focus();
        }
        else
        {
            if (BindingContext is ProcessViewModel viewModel) viewModel.HideKeyboard();
        }
    }

    private void VisualPart_Focused(object sender, FocusEventArgs e)
    {
        if (sender is View view && view.BindingContext is BindableVisualPart vp && BindingContext is ProcessViewModel viewModel) viewModel.FocusChangedTo?.Execute(vp);
    }

    protected override bool OnBackButtonPressed()
    {
        if (BindingContext is ProcessViewModel viewModel && viewModel.BackPressCommand.CanExecute(null))
        {
            viewModel.BackPressCommand.Execute(null);
            return true;
        }
        return base.OnBackButtonPressed();
    }
}