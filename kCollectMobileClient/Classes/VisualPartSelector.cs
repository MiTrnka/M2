using kCollectMobileClient.Objects.VisualContainers;
using Kodys.Diagram.Data.Parts;

namespace kCollectMobileClient.Classes;

internal class VisualPartSelector : DataTemplateSelector
{
    public DataTemplate? LabelTemplate { get; set; }
    public DataTemplate? TextBoxTemplate { get; set; }
    public DataTemplate? NumberLabelTemplate { get; set; }
    public DataTemplate? NumberInputTemplate { get; set; }
    public DataTemplate? DecimalLabelTemplate { get; set; }
    public DataTemplate? DecimalInputTemplate { get; set; }
    public DataTemplate? DateTimeLabelTemplate { get; set; }
    public DataTemplate? DateTimePickerTemplate { get; set; }
    public DataTemplate? CheckboxTemplate { get; set; }
    public DataTemplate? RadioButtonTemplate { get; set; }
    public DataTemplate? ButtonTemplate { get; set; }
    public DataTemplate? ComboboxTemplate { get; set; }
    public DataTemplate? BoolLabelTemplate { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        if (item is not BindableVisualPart bindableVisualPart) throw new ArgumentException($"{nameof(VisualPartSelector)} can process only type {nameof(BindableVisualPart)}");
        var template = bindableVisualPart.Subtype switch
        {
            VisualTypes.Label => LabelTemplate,
            VisualTypes.TextInput => TextBoxTemplate,
            VisualTypes.NumberLabel => NumberLabelTemplate,
            VisualTypes.NumberInput => NumberInputTemplate,
            VisualTypes.DecimalLabel => DecimalLabelTemplate,
            VisualTypes.DecimalInput => DecimalInputTemplate,
            VisualTypes.DateTimeLabel => DateTimeLabelTemplate,
            VisualTypes.DateTimePicker => DateTimePickerTemplate,
            VisualTypes.Checkbox => CheckboxTemplate,
            VisualTypes.RadioButton => RadioButtonTemplate,
            VisualTypes.Button => ButtonTemplate,
            VisualTypes.Combobox => ComboboxTemplate,
            VisualTypes.BooleanLabel => BoolLabelTemplate,
            //VisualTypes.ListView => throw new NotImplementedException(),
            _ => throw new ArgumentException($"DataTemplate not implemented for type {bindableVisualPart.GetType()}!"),
        };
        return template ?? throw new ArgumentException($"DataTemplate not set for type {bindableVisualPart.GetType()}!");
    }
}