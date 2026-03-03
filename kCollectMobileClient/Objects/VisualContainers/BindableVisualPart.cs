using Kodys.Diagram.Data.Parts;
using Kodys.Diagram.Data.Parts.VisualParts;
using Kodys.Maui.BarcodeScanning;
using Kodys.Maui.CommonUtils;

namespace kCollectMobileClient.Objects.VisualContainers;

public abstract class BindableVisualPart : BindableBase
{
    protected string valueName;
    public string ValueName { get => valueName; set => base.SetProperty(ref valueName, value); }
    public bool IsValueNameVisible => !string.IsNullOrWhiteSpace(ValueName);
    public VisualTypes Subtype { get; set; }
    public string Id { get; } = Guid.NewGuid().ToString();
    public virtual void ParseScannedData(Barcode barcode) { }
}

public class BindableStringPart : BindableVisualPart
{
    public BindableStringPart(StringVisualPart visualPart)
    {
        VisualPart = visualPart;
        text = visualPart.Value.Value;
        valueName = visualPart.ValueName.Value;
        Subtype = visualPart.Subtype;
    }

    private string text;
    public string Text
    {
        get => text;
        set
        {
            base.SetProperty(ref text, value);
            VisualPart.Value.Value = value;
        }
    }

    public StringVisualPart VisualPart { get; set; }

    public override void ParseScannedData(Barcode barcode)
    {
        Text = barcode.Data;
    }
}

public class BindableNumberPart : BindableVisualPart
{
    public BindableNumberPart(NumberVisualPart visualPart)
    {
        VisualPart = visualPart;
        number = visualPart.Value.Value;
        valueName = visualPart.ValueName.Value;
        Subtype = visualPart.Subtype;
    }

    private int number;
    public int Number
    {
        get => number;
        set
        {
            base.SetProperty(ref number, value);
            VisualPart.Value.Value = value;
        }
    }

    public NumberVisualPart VisualPart { get; set; }

    public override void ParseScannedData(Barcode barcode)
    {
        if (int.TryParse(barcode.Data, out var number)) Number = number;
    }
}

public class BindableDateTimePart : BindableVisualPart
{
    public BindableDateTimePart(DatetimeVisualPart visualPart)
    {
        VisualPart = visualPart;
        datetime = visualPart.Value.Value;
        valueName = visualPart.ValueName.Value;
        Subtype = visualPart.Subtype;
    }

    private DateTime datetime;
    public DateTime Datetime
    {
        get => datetime;
        set
        {
            base.SetProperty(ref datetime, value);
            VisualPart.Value.Value = value;
        }
    }

    public DatetimeVisualPart VisualPart { get; set; }
}

public class BindableBoolPart : BindableVisualPart
{
    public BindableBoolPart(BoolVisualPart visualPart)
    {
        VisualPart = visualPart;
        boolValue = visualPart.Value.Value;
        valueName = visualPart.ValueName.Value;
        Subtype = visualPart.Subtype;
    }

    private bool boolValue;
    public bool BoolValue
    {
        get => boolValue;
        set
        {
            base.SetProperty(ref boolValue, value);
            VisualPart.Value.Value = value;
        }
    }

    public BoolVisualPart VisualPart { get; set; }
}

public class BindableDecimalPart : BindableVisualPart
{
    public BindableDecimalPart(DecimalVisualPart visualPart)
    {
        VisualPart = visualPart;
        number = visualPart.Value.Value;
        valueName = visualPart.ValueName.Value;
        Subtype = visualPart.Subtype;
    }

    private decimal number;
    public decimal Number
    {
        get => number;
        set
        {
            base.SetProperty(ref number, value);
            VisualPart.Value.Value = value;
        }
    }

    public DecimalVisualPart VisualPart { get; set; }
}