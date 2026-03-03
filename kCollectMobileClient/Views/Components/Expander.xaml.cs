using kCollectMobileClient.Services;

namespace kCollectMobileClient.Views.Components; 
public partial class Expander: ContentView {

    public static readonly BindableProperty ExpandedProperty = BindableProperty.Create(nameof(Expanded), typeof(bool), typeof(bool), default(bool));

    public static readonly BindableProperty HeaderProperty = BindableProperty.Create(nameof(Header), typeof(IView), typeof(Expander));
    public static readonly BindableProperty BodyProperty = BindableProperty.Create(nameof(Body), typeof(IView), typeof(Expander));


    public static readonly BindableProperty IconWidthRequestProperty = BindableProperty.Create(nameof(IconWidthRequest), typeof(decimal), typeof(decimal), default(decimal));
    public static readonly BindableProperty IconHeightRequestProperty = BindableProperty.Create(nameof(IconHeightRequest), typeof(decimal), typeof(decimal), default(decimal));

    public string IconName
    {
        get
        {
            if (Expanded) return "expandup.png";
            return "expanddown.png";
        }
    }

    public bool Expanded {
        get { return (bool)GetValue(ExpandedProperty); }
        set { SetValue(ExpandedProperty, value); }
    }

    public IView Header
    {
        get => (IView)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public IView Body
    {
        get => (IView)GetValue(BodyProperty);
        set => SetValue(BodyProperty, value);
    }

    public decimal IconWidthRequest
    {
        get { return (decimal)GetValue(IconWidthRequestProperty); }
        set { SetValue(IconWidthRequestProperty, value); }
    }

    public decimal IconHeightRequest
    {
        get { return (decimal)GetValue(IconHeightRequestProperty); }
        set { SetValue(IconHeightRequestProperty, value); }
    }

    public Expander()
    {
        InitializeComponent();
    }

    private void ImageButton_Clicked(object sender, EventArgs e)
    {
        Expanded = !Expanded;
        base.OnPropertyChanged(nameof(IconName));
    }
}
