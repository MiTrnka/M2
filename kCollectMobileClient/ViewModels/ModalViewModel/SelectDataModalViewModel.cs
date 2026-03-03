using kCollectMobileClient.Classes;
using kCollectMobileClient.Common;
using kCollectMobileClient.Objects.VisualContainers;
using kCollectMobileClient.Resources.Translations;
using kCollectMobileClient.Services.Interface;
using kCollectMobileClient.ViewModels.Base;
using Kodys.Diagram.Data.Parts;
using Kodys.Maui.BarcodeScanning;
using Microsoft.Extensions.Logging;
using System.Text.Json.Nodes;

namespace kCollectMobileClient.ViewModels.ModalViewModel;

[ScannerInitialState(ScannerState.Disable)]
public class SelectDataModalViewModel : ModalViewModelBase<JsonObject>
{
    private readonly IParameterStorage parameterStorage;
    List<DataPart> DataParts { get; set; }

    public ObservableRangeCollection<DataItem> Data { get; set; }
    public Command DataItemSelected { get; set; }
    public Command BackPressCommand { get; private set; }

    public SelectDataModalViewModel(
        ILocalizationManager localizationManager,
        IUserLoginData userLoginData,
        IUserSettings userSettings,
        IParameterStorage parameterStorage,
        ILogger<SelectDataModalViewModel> logger,
        IScannerService scannerService) : base(localizationManager, userLoginData, userSettings, parameterStorage, logger, scannerService)
    {
        this.parameterStorage = parameterStorage;
        Data = [];
        DataItemSelected = new Command<DataItem>(async dataItem => await SelectDataItem(dataItem));
        BackPressCommand = new Command(async _ => await BackPressHandler());
    }

    public override Task InitializeAsync(IDictionary<string, object> parameters)
    {
        var parameter = parameterStorage.GetAndRemove<SelectDataParameter>(ParameterStorageKeys.SelectData);
        DataParts = parameter.DataDefinition.Parts
            .OfType<DataPart>()
            .Where(dp => !dp.IsInternal)
            .Where(dp => dp.Subtype is not DataTypes.OneStructure)
            .Where(dp => dp.Subtype is not DataTypes.ListStructure)
            .ToList();
        Data.ReplaceRange(parameter.Data.Select(ParseJsonObject));
        return base.InitializeAsync(parameters);
    }

    public async Task SelectDataItem(DataItem dataItem)
    {
        Result = dataItem.JsonObject;
        await Close();
    }

    private DataItem ParseJsonObject(JsonObject jsonObject)
    {
        List<Pair> keyValues = [];
        foreach (var dataPart in DataParts)
        {
            var key = dataPart.Name.Value;
            var jsonObjectKey = dataPart.Id.Value.ToString();
            if (!jsonObject.ContainsKey(jsonObjectKey)) continue;
            var value = dataPart.Subtype switch
            {
                DataTypes.Bool => jsonObject[jsonObjectKey]!.GetValue<bool>() ? LocalizationManager[nameof(kCollectTranslations.Common_Yes)] : LocalizationManager[nameof(kCollectTranslations.Common_No)],
                DataTypes.DateTime => jsonObject[jsonObjectKey]!.GetValue<DateTime>().ToString(),
                DataTypes.Number => jsonObject[jsonObjectKey]!.GetValue<int>().ToString(),
                DataTypes.String => jsonObject[jsonObjectKey]!.GetValue<string>(),
                DataTypes.Decimal => jsonObject[jsonObjectKey]!.GetValue<decimal>().ToString(),
                _ => string.Empty
            };
            keyValues.Add(new Pair
            {
                Key = key,
                Value = value
            });
        }
        return new DataItem
        {
            Values = keyValues,
            JsonObject = jsonObject,
        };
    }

    private async Task BackPressHandler()
    {
        var confirm = await Shell.Current.DisplayAlert(
                LocalizationManager[nameof(kCollectTranslations.Common_Confirmation)],
                LocalizationManager[nameof(kCollectTranslations.Views_Process_DialogConfirmLeave_Title)],
                LocalizationManager[nameof(kCollectTranslations.Common_Ok)],
                LocalizationManager[nameof(kCollectTranslations.Common_Cancel)]);
        if (!confirm) return;

        await Shell.Current.GoToAsync(NavigationKeys.Back);
    }

    protected override void OnScan(Barcode barcode) { }
}
