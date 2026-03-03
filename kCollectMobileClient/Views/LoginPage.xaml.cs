using kCollectMobileClient.ViewModels;
using Kodys.Maui.BarcodeScanning;

namespace kCollectMobileClient.Views;

public partial class LoginPage : ContentPage
{
	public LoginPage ()
	{
		InitializeComponent();
	}

	public LoginPage(LoginViewModel viewModel) : this()
	{
		this.SetViewModel(viewModel);
	}
}