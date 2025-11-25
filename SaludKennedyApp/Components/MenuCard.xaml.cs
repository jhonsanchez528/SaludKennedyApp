namespace SaludKennedyApp.Components;

public partial class MenuCard : ContentView
{
    public event EventHandler Tapped;
    public MenuCard()
	{
		InitializeComponent();

	}

    private async void OnCardTapped(object sender, EventArgs e)
    {
        // Escala hacia adentro para dar efecto táctil
        await CardFrame.ScaleTo(0.95, 100, Easing.CubicIn);
        // Regresa a su tamaño normal
        await CardFrame.ScaleTo(1, 100, Easing.CubicOut);

        // Dispara el evento externo
        Tapped?.Invoke(this, EventArgs.Empty);
    }

    // Propiedades para binding
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(MenuCard), string.Empty);

    public static readonly BindableProperty IconProperty =
        BindableProperty.Create(nameof(Icon), typeof(string), typeof(MenuCard), string.Empty);

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Icon
    {
        get => (string)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }
}