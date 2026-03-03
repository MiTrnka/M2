using CommunityToolkit.Maui.Alerts;
using kCollectMobileClient.Resources.Translations;
using kCollectMobileClient.Service;
using kCollectMobileClient.Services.Interface;
using kCollectMobileClient.ViewModels.Base;
using Kodys.Maui.BarcodeScanning;
using Microsoft.Extensions.Logging;

namespace kCollectMobileClient.ViewModels;

public class FeedbackViewModel : ViewModelBase
{
    public Command BackPressCommand { get; set; }
    public Command<int> StarPressed { get; set; }
    public Command SendCommand { get; set; }
    private string feedbackText = string.Empty;
    public string FeedbackText {
        get => feedbackText; set {
            CanSendFeedback = true;
            SetProperty(ref feedbackText, value);
        }
    }
    private bool canSendFeedback;
    public bool CanSendFeedback {
        get => canSendFeedback;
        set => SetProperty(ref canSendFeedback, value);
    }

    private int starCount;
    private readonly IkCollectAPI kCollectAPI;

    public int StarCount {
        get => starCount;
        set => SetProperty(ref starCount, value);
    }

    public FeedbackViewModel(
        IkCollectAPI kCollectAPI,
        ILocalizationManager localizationManager,
        IScannerService scannerService,
        IUserLoginData userLoginData,
        IUserSettings userSettings,
        IParameterStorage parameterStorage,
        ILogger<FeedbackViewModel> logger) : base(localizationManager, userLoginData, userSettings, parameterStorage, logger, scannerService)
    {
        BackPressCommand = new Command(async () => await ShowFlyoutMenuOnBackPress(), () => !IsBusy);
        StarPressed = new Command<int>(starCount => {
            CanSendFeedback = true;
            if (starCount == StarCount) StarCount--;
            else StarCount = starCount;
        });
        SendCommand = GetCatchDelegateCommand(Send, () => !IsBusy);
        ClearData();
        this.kCollectAPI = kCollectAPI;
    }

    private async Task Send() {
        if (IsBusy) return;
        using (var busyIndicator = BusyIndicator) {
            if (FeedbackText.Length == 0) {
                var confirm = await Shell.Current.DisplayAlert(
                    LocalizationManager[nameof(kCollectTranslations.Common_Confirmation)],
                    LocalizationManager[nameof(kCollectTranslations.Views_Feedback_DialogConfirmEmptyFeedback_Message)],
                    LocalizationManager[nameof(kCollectTranslations.Common_Ok)],
                    LocalizationManager[nameof(kCollectTranslations.Common_Cancel)]);
                if (!confirm) return;
            }
            busyIndicator.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Feedback_BusyText_Sending)];
            await kCollectAPI.UploadFeedbackAsync(new KCollect.Shared.DTO.Common.Requests.FeedbackRequest {
                Stars = StarCount,
                Comment = FeedbackText,
            });
            ClearData();
        }
        await Shell.Current.DisplaySnackbar(LocalizationManager[nameof(kCollectTranslations.Views_Feedback_Toast_SuccesfulSend)]);
    }

    private void ClearData() {
        StarCount = 0;
        FeedbackText = string.Empty;
        CanSendFeedback = false;
    }
}
