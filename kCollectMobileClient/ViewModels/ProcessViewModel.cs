using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Mvvm.Messaging;
using kCollectMobileClient.Classes;
using kCollectMobileClient.Common;
using kCollectMobileClient.Messaging;
using kCollectMobileClient.Objects;
using kCollectMobileClient.Objects.VisualContainers;
using kCollectMobileClient.Resources.Translations;
using kCollectMobileClient.Services;
using kCollectMobileClient.Services.Interface;
using kCollectMobileClient.ViewModels.Base;
using kCollectMobileClient.Views.Modal;
using Kodys.Diagram.Data.Arguments;
using Kodys.Diagram.Data.Nodes;
using Kodys.Diagram.Data.Parts;
using Kodys.Diagram.Data.Parts.VisualParts;
using Kodys.Diagram.Data.Translations;
using Kodys.Diagram.Data.Validators;
using Kodys.Diagram.Data.Validators.NumberValidators;
using Kodys.Diagram.Data.Validators.StringValidators;
using Kodys.Maui.BarcodeScanning;
using Kodys.StateMachineEngine;
using Kodys.StateMachineEngine.Errors;
using Kodys.StateMachineEngine.Extensions;
using Kodys.StateMachineEngine.Notifications;
using Microsoft.Extensions.Logging;
using System.Text.Json.Nodes;

namespace kCollectMobileClient.ViewModels;

[ScannerInitialState(ScannerState.Enable)]
public class ProcessViewModel : ScannerViewModelBase, IDisposable, IUserInteraction
{
    private string stateLabel = string.Empty;
    private Engine stateMachineEngine;
    private bool isScanning;
    private bool isScanAvailable;
    private bool isScanButtonVisible;
    private bool isOkButtonVisible;
    private bool isContinueEnigneButtonVisible;
    private bool isEngineActive = false;
    private bool isModalActive = false;
    private CancellationTokenSource? engineCancellationTokenSource;
    private BindableVisualPart? focusedVisualPart;
    private readonly ModalService modalService;
    private readonly IUserSettings userSettings;
    private readonly IKeyboardHelper keyboardHelper;
    private readonly IActualProcessNameProvider actualProcessNameProvider;
    private readonly IPersistantDataStorage persistantDataStorage;
    private readonly IDataService dataService;
    public delegate void FocusVisualItemAction(BindableVisualPart item);
    public event FocusVisualItemAction FocusVisualItem;

    public string StateLabel { get => stateLabel; private set => SetProperty(ref stateLabel, value); }
    public ObservableRangeCollection<BindableVisualPart> VisualElements { get; private set; }
    public bool IsScanning { get => isScanning; set => SetProperty(ref isScanning, value); }
    public bool IsScanAvailable { get => isScanAvailable; set => SetProperty(ref isScanAvailable, value); }
    public bool IsOkButtonVisible { get => isOkButtonVisible; set => SetProperty(ref isOkButtonVisible, value); }
    public bool IsContinueEnigneButtonVisible { get => isContinueEnigneButtonVisible; set => SetProperty(ref isContinueEnigneButtonVisible, value); }
    public bool IsScanButtonVisible { get => isScanButtonVisible && !ScannerService.IsHardwareScanner; set => SetProperty(ref isScanButtonVisible, value); }

    public Command OkButtonPress { get; private set; }
    public Command<VisualPart?> UserInteraction { get; private set; }
    public Command ScanButtonPress { get; private set; }
    public Command SelectItemListView { get; private set; }
    public Command<BindableVisualPart> FocusChangedTo { get; private set; }
    public Command<BindableVisualPart> FocusNextFrom { get; private set; }
    public Command TextBoxNext { get; private set; }
    public Command BackPressCommand { get; private set; }
    public Command ButtonClicked { get; private set; }


    public ProcessViewModel(
        ModalService modalService,
        IUserSettings userSettings,
        IKeyboardHelper keyboardHelper,
        IActualProcessNameProvider actualProcessNameProvider,
        IPersistantDataStorage persistantDataStorage,
        IDataService dataService,
        ILocalizationManager localizationManager,
        IScannerService scannerService,
        IUserLoginData userLoginData,
        IParameterStorage parameterStorage,
        ILogger<ProcessViewModel> logger) : base(localizationManager, userLoginData, userSettings, parameterStorage, logger, scannerService)
    {
        VisualElements = new();
        this.modalService = modalService;
        this.userSettings = userSettings;
        this.keyboardHelper = keyboardHelper;
        this.persistantDataStorage = persistantDataStorage;
        this.dataService = dataService;
        this.actualProcessNameProvider = actualProcessNameProvider;
        IsOkButtonVisible = false;
        UserInteraction = GetCatchDelegateCommand<VisualPart?>(ProcessToNextVisualNode, (_) => !IsBusy);
        FocusChangedTo = GetCatchDelegateCommand<BindableVisualPart>(vp => focusedVisualPart = vp, (_) => !IsBusy);
        FocusNextFrom = GetCatchDelegateCommand<BindableVisualPart>(ProcessFocusNextFrom, (_) => !IsBusy);
        ScanButtonPress = GetCatchDelegateCommand(() => ScannerService.SoftwareTrigger(true), () => !IsBusy);
        BackPressCommand = GetCatchDelegateCommand(BackPressHandler, () => !IsBusy);
        LocalizationManager.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName == nameof(LocalizationManager.CurrentCulture) && stateMachineEngine is not null) RefreshVisualElements(stateMachineEngine.CurrentNode);
        };
        RegisterMessengerEvents();
    }

    private void RegisterMessengerEvents()
    {
        WeakReferenceMessenger.Default.Register<ProcessUpdateMessage>(this, async (sender, process) =>
        {
            if (isEngineActive && (stateMachineEngine?.StateMachine.Id.Id.Equals(process.Value.Id) ?? false))
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    keyboardHelper.HideKeyboard();
                    var restart = await Shell.Current.DisplayAlert(
                        LocalizationManager[nameof(kCollectTranslations.Views_Process_UpdatedProcessAvailabel_Title)],
                        LocalizationManager[nameof(kCollectTranslations.Views_Process_UpdatedProcessAvailabel_Message)],
                        LocalizationManager[nameof(kCollectTranslations.Common_Yes)],
                        LocalizationManager[nameof(kCollectTranslations.Common_No)]);
                    if (restart)
                    {
                        engineCancellationTokenSource?.Cancel();
                        if (isModalActive) await Shell.Current.Navigation.PopModalAsync(animated: false);
                        await LoadAndStartProcess(new ProcessMetadata { Id = process.Value.Id, Name = process.Value.Name });
                    }
                });
            }
        });
        WeakReferenceMessenger.Default.Register<ProcessDeleteMessage>(this, async (sender, process) =>
        {
            if (isEngineActive && (stateMachineEngine?.StateMachine.Id.Id.Equals(process.Value) ?? false))
            {
                await MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    keyboardHelper.HideKeyboard();
                    var leave = await Shell.Current.DisplayAlert(
                        LocalizationManager[nameof(kCollectTranslations.Views_Process_ProcessDeleted_Title)],
                        LocalizationManager[nameof(kCollectTranslations.Views_Process_ProcessDeleted_Message)],
                        LocalizationManager[nameof(kCollectTranslations.Common_Yes)],
                        LocalizationManager[nameof(kCollectTranslations.Common_No)]);
                    if (leave)
                    {
                        engineCancellationTokenSource?.Cancel();
                        if (isModalActive) await Shell.Current.Navigation.PopModalAsync(animated: false);
                        await LeaveAsync();
                    }
                });
            }
        });
    }

    public override async Task InitializeAsync(IDictionary<string, object> parameters)
    {
        var processMetadata = ParameterStorage.GetAndRemove<ProcessMetadata>(ParameterStorageKeys.ProcessMetadata) ?? throw new Exception("ProcessMetadata are null!");
        await LoadAndStartProcess(processMetadata);
    }

    private async Task LoadAndStartProcess(ProcessMetadata processMetadata)
    {
        try
        {
            var process = await dataService.GetProcessAsync(processMetadata.Id) ?? throw new Exception("Process is null!");
            var globalDataDefinition = await dataService.GetGlobalDataDefinition() ?? throw new Exception("GlobalDataDefinition is null!");
            actualProcessNameProvider.SetName(process.Name);
            IsScanAvailable = true;
            stateMachineEngine = new(process.StateMachine, globalDataDefinition, persistantDataStorage, this);
            stateMachineEngine.Notifications += HandleEngineNotification;
            isEngineActive = true;
            engineCancellationTokenSource = new();
            await ProcessToNextVisualNode();
        }
        catch (Exception ex)
        {
            await ProcessExceptionAsync(ex);
        }
    }

    public void HideKeyboard() => keyboardHelper.HideKeyboard();

    public async Task ProcessToNextVisualNode(VisualPart? userPartInteraction = null)
    {
        IsContinueEnigneButtonVisible = false;
        focusedVisualPart = null;
        using var bi = BusyIndicator;
        try
        {
            bi.BusyText = LocalizationManager[nameof(kCollectTranslations.Views_Process_BusyText_TransitionToNextState)];
            var firstNodeResult = await Task.Run(async () => await stateMachineEngine.NextVisualNode(userPartInteraction, engineCancellationTokenSource?.Token));
            if (firstNodeResult.IsOk)
            {
                RefreshVisualElements(firstNodeResult.Value);
            }
            else
            {
                await ProcessErrorAsync(firstNodeResult.Error);
            }
        }
        catch (OperationCanceledException)
        {
            RefreshVisualElements(stateMachineEngine.CurrentNode);
            if (stateMachineEngine.CurrentNode is not VisualNode && VisualElements.Count == 0)
            {
                IsContinueEnigneButtonVisible = true;
                StateLabel = LocalizationManager[nameof(kCollectTranslations.Views_Process_Engine_Paused)];
            }
        }
    }

    private async Task ProcessFocusNextFrom(BindableVisualPart fromVisualPart)
    {
        var nextVisualPart = VisualElements.SkipWhile(ve => ve != fromVisualPart).Skip(1).FirstOrDefault(part => part.Subtype is VisualTypes.TextInput or VisualTypes.NumberInput);
        if (nextVisualPart is not null) FocusVisualItem?.Invoke(nextVisualPart);
        else if (userSettings.AutomaticNextStateAfterLastScan) await ProcessToNextVisualNode();
        else
        {
            keyboardHelper.HideKeyboard();
        }
    }

    private async void HandleEngineNotification(object? _, Notification notification)
    {
        var text = GetNotificationTextByType(notification.Type);
        switch (notification)
        {
            case NotificationWithAction withAction:
                await Shell.Current.DisplaySnackbar(
                text,
                actionButtonText: GetNotificationButtonByType(notification.Type),
                action: withAction.Action);
                break;
            default:
                await Shell.Current.DisplaySnackbar(text);
                break;
        }
    }

    private string GetNotificationTextByType(NotificationType type) =>
        type switch
        {
            NotificationType.PossibleLoop => kCollectTranslations.Views_Process_LoopDetected_Title,
            _ => type.ToString(),
        };
    private string GetNotificationButtonByType(NotificationType type) =>
        type switch
        {
            NotificationType.PossibleLoop => LocalizationManager[nameof(kCollectTranslations.Views_Process_LoopDetected_Stop)],
            _ => type.ToString(),
        };

    private async Task ProcessErrorAsync(AdvanceError error)
    {
        var message = error switch
        {
            InvalidNodeError ine => $"{LocalizationManager[nameof(kCollectTranslations.Dialog_Error_Message)]}: {error} [{ine.NodeId.Value}]",
            MissingDataDefinitionError mdde => $"{LocalizationManager[nameof(kCollectTranslations.Dialog_Error_Message)]}: {error} [{mdde.DataNodeId.Value}]",
            ValidationFailError vfe => string.Join(Environment.NewLine, vfe.FailedValidations.Select(v => $"{GetVisibleTextForStringArgument(v.PartDescription)}: {GetValidatorTypeText(v.Validator)} {GetValidatorViolationText(v.Validator)}")),
            IErrorWithDescription desc => desc.Description,
            LinkNotDefinedError lnd => string.Format(LocalizationManager[nameof(kCollectTranslations.Dialog_Error_Missing_Link_Error)], lnd.FromNode.GetType().Name),
            _ => $"{LocalizationManager[nameof(kCollectTranslations.Dialog_Error_Message)]}: {error}",
        };
        Logger?.LogError(message);
        if (error is UserInteractionFailError)
        {
            // If user did NOT select data than we need to leave process
            await LeaveAsync();
        }
        else
        {
            await Shell.Current.DisplayAlert(
                            LocalizationManager[nameof(kCollectTranslations.Dialog_Error_Title)],
                            message,
                            LocalizationManager[nameof(kCollectTranslations.Common_Ok)]);
        }
    }

    private string GetValidatorTypeText(IValidator validator) =>
        validator switch
        {
            StringRegexValidator val => LocalizationManager[nameof(kCollectTranslations.ValidatorTypes_Regex)],
            StringLengthValidator val => LocalizationManager[nameof(kCollectTranslations.ValidatorTypes_Length)],
            NumberMinMaxValidator val => LocalizationManager[nameof(kCollectTranslations.ValidatorTypes_MaxIntValue)],
            _ => string.Empty
        };

    private string GetValidatorViolationText(IValidator validator) =>
        validator switch
        {
            StringLengthValidator val => $"[{(val.MinInclusive.HasValue ? val.MinInclusive.ToString() : "-∞")},{(val.MaxInclusive.HasValue ? val.MaxInclusive.ToString() : "∞")}]",
            StringRegexValidator val => $"[{val.Pattern}]",
            NumberMinMaxValidator val => $"[{(val.MinInclusive.HasValue ? val.MinInclusive.ToString() : "-∞")},{(val.MaxInclusive.HasValue ? val.MaxInclusive.ToString() : "∞")}]",
            _ => string.Empty
        };

    private void RefreshVisualElements(Node currentNode)
    {
        focusedVisualPart = null;
        if (currentNode is not VisualNode visualNode)
        {
            VisualElements.Clear();
            return;
        }
        StateLabel = GetVisibleTextForStringArgument(visualNode.Title);
        var vc = visualNode.Parts.OfType<VisualPart>().Select(part => part switch
        {
            StringVisualPart p => new BindableStringPart(p) { Text = GetVisibleTextForStringArgument(p.Value), ValueName = GetVisibleTextForStringArgument(p.ValueName) },
            NumberVisualPart p => new BindableNumberPart(p) { ValueName = GetVisibleTextForStringArgument(p.ValueName) },
            DecimalVisualPart p => new BindableDecimalPart(p) { ValueName = GetVisibleTextForStringArgument(p.ValueName) },
            DatetimeVisualPart p => new BindableDateTimePart(p) { ValueName = GetVisibleTextForStringArgument(p.ValueName) },
            BoolVisualPart p => new BindableBoolPart(p) { ValueName = GetVisibleTextForStringArgument(p.ValueName) },
            _ => (BindableVisualPart?)null,
        })
        .Where(p => p is not null)
        .OfType<BindableVisualPart>()
        .ToList();
        VisualElements.ReplaceRange(vc);
        IsOkButtonVisible = visualNode.DefaultOkButtonVisible;
    }

    private string GetVisibleTextForStringArgument(StringArgument argument)
    {
        if (argument.Type == StringArgumentTypes.Translation)
        {
            return stateMachineEngine.StateMachine.Translations.GetTranslationOrDefault(argument.Value) ?? argument.Value;
        }
        else
        {
            return argument.Value;
        }
    }

    private string GetVisibleTextForStringArgument(StaticOrTranslatedStringArgument argument)
    {
        if (argument.Type == StaticOrTranslatedStringArgumentTypes.Translation)
        {
            return stateMachineEngine.StateMachine.Translations.GetTranslationOrDefault(argument.Value) ?? argument.Value;
        }
        else
        {
            return argument.Value;
        }
    }

    private async Task BackPressHandler()
    {
        var confirm = await Shell.Current.DisplayAlert(
                LocalizationManager[nameof(kCollectTranslations.Common_Confirmation)],
                LocalizationManager[nameof(kCollectTranslations.Views_Process_DialogConfirmLeave_Title)],
                LocalizationManager[nameof(kCollectTranslations.Common_Ok)],
                LocalizationManager[nameof(kCollectTranslations.Common_Cancel)]);
        if (!confirm) return;

        await LeaveAsync();
    }

    private async Task LeaveAsync()
    {
        actualProcessNameProvider.ResetName();
        isEngineActive = false;
        await Shell.Current.GoToAsync(NavigationKeys.Back);
    }

    protected override void OnScan(Barcode barcode)
    {
        var partToFillIn = focusedVisualPart ?? GetFirstInputVisualPart();
        partToFillIn?.ParseScannedData(barcode);
        if (partToFillIn is not null && userSettings.JumpToNextTextBoxAfterScan) ProcessFocusNextFrom(partToFillIn);
    }

    private BindableVisualPart? GetFirstInputVisualPart() =>
        VisualElements.FirstOrDefault(ve => ve.Subtype is VisualTypes.TextInput or VisualTypes.NumberInput);

    public void Dispose()
    {
        stateMachineEngine.Notifications -= HandleEngineNotification;
    }

    public async Task<JsonObject?> DataSelectionAsync(IList<JsonObject> data, DataNode dataDefinition)
    {
        isModalActive = true;
        try
        {
            var result = await modalService.ModalPageResultAsync<SelectDataModalPage, JsonObject>(
                p => p.AddOrReplace(ParameterStorageKeys.SelectData, new SelectDataParameter(data, dataDefinition))
                );
            return result;
        }
        finally
        {
            isModalActive = false;
        }
    }
}
