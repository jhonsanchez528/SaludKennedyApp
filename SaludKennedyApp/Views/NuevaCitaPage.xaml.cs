namespace SaludKennedyApp.Views;

public partial class NuevaCitaPage : ContentPage
{
    DateTime fechaActual = DateTime.Today;

    public string EspecialidadSeleccionada { get; set; } = "Medicina General";
    public string HoraSeleccionada { get; set; } = "3:00 PM";
    public string MedicoSeleccionado { get; set; } = "Pepito Pérez";

    public NuevaCitaPage()
    {
        InitializeComponent();
        BindingContext = this;
        GenerarCalendario();
    }

    void GenerarCalendario()
    {
        CalendarGrid.Children.Clear();

        // FILAS DEL CALENDARIO
        for (int i = 0; i < 7; i++)
            CalendarGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        for (int i = 0; i < 7; i++)
            CalendarGrid.ColumnDefinitions.Add(new ColumnDefinition());

        string[] dias = { "L", "M", "M", "J", "V", "S", "D" };

        // Cabecera días
        for (int i = 0; i < dias.Length; i++)
        {
            CalendarGrid.Add(new Label
            {
                Text = dias[i],
                HorizontalOptions = LayoutOptions.Center,
                FontAttributes = FontAttributes.Bold,
                TextColor = Colors.Black
            }, i, 0);
        }

        DateTime primerDia = new DateTime(fechaActual.Year, fechaActual.Month, 1);
        int offset = ((int)primerDia.DayOfWeek + 6) % 7;

        int dia = 1;

        for (int fila = 1; fila < 7; fila++)
        {
            for (int col = 0; col < 7; col++)
            {
                if (fila == 1 && col < offset) continue;
                if (dia > DateTime.DaysInMonth(fechaActual.Year, fechaActual.Month)) return;

                var label = new Label
                {
                    Text = dia.ToString(),
                    FontSize = 16,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    TextColor = Colors.Black
                };

                // Día seleccionado (hoy)
                if (dia == fechaActual.Day)
                {
                    label.TextColor = Colors.White;
                    label.BackgroundColor = Color.FromArgb("#2F4654");
                    label.Padding = 10;
                   // label.CornerRadius = 20;
                }

                CalendarGrid.Add(label, col, fila);
                dia++;
            }
        }
    }
}