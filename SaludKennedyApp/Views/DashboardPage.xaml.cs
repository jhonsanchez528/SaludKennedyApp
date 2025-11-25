namespace SaludKennedyApp.Views;

public partial class DashboardPage : ContentPage
{
	public DashboardPage()
	{
		InitializeComponent();
	}

    private async void GoCitas(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CitasPage());
    }
    private async void GoAgendar(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NuevaCitaPage());
    }
}