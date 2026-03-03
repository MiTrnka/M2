using kCollectMobileClient.ViewModels.ModalViewModel;
using System.Text.Json.Nodes;

namespace kCollectMobileClient.Views.Modal;

public partial class SelectDataModalPage : ModalPageBase<JsonObject>
{
	public SelectDataModalPage(SelectDataModalViewModel viewModel) : base(viewModel)
    {
		InitializeComponent();
	}

    protected override bool OnBackButtonPressed()
    {
        (BindingContext as SelectDataModalViewModel)?.BackPressCommand.Execute(this);
        return true;
    }
}