namespace SaludKennedyApp.Views;

public partial class CitasPage : ContentPage
{
	public CitasPage()
	{
		InitializeComponent();
	}

    private async void GoCitasDetalles(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DetalleCitaPage());
    }

}