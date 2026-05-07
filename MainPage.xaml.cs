using System;
using Microsoft.Maui.Controls;

namespace NOTAS_ESTUDIANTE
{
    public partial class MainPage : ContentPage
    {
        private string usuarioConectado;

        public MainPage(string usuario)
        {
            InitializeComponent();
            usuarioConectado = usuario;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Silenciamos la advertencia de obsolescencia solo para esta llamada
#pragma warning disable CS0618
            await DisplayAlert("Bienvenido", $"Usuario conectado: {usuarioConectado}", "OK");
#pragma warning restore CS0618
        }

        private async void OnCalcularClicked(object? sender, EventArgs e)
        {
            if (PickerEstudiantes.SelectedIndex == -1)
            {
#pragma warning disable CS0618
                await DisplayAlert("Error", "Debe seleccionar un estudiante.", "OK");
#pragma warning restore CS0618
                return;
            }

            string estudiante = PickerEstudiantes.SelectedItem?.ToString() ?? "Desconocido";

            // CORRECCIÓN DEL ERROR FATAL: Usamos ToShortDateString() sin argumentos
            string fecha = string.Format("{0:dd/MM/yyyy}", DatePickerFecha.Date);

            if (!ValidarNota(EntrySeguimiento1.Text, out double seg1) ||
                !ValidarNota(EntryExamen1.Text, out double exa1) ||
                !ValidarNota(EntrySeguimiento2.Text, out double seg2) ||
                !ValidarNota(EntryExamen2.Text, out double exa2))
            {
#pragma warning disable CS0618
                await DisplayAlert("Error", "Ingrese valores numéricos válidos entre 0 y 10.", "OK");
#pragma warning restore CS0618
                return;
            }

            double notaParcial1 = (seg1 * 0.3) + (exa1 * 0.2);
            double notaParcial2 = (seg2 * 0.3) + (exa2 * 0.2);
            double notaFinal = notaParcial1 + notaParcial2;

            string estado = notaFinal >= 7 ? "APROBADO" :
                           (notaFinal >= 5 ? "COMPLEMENTARIO" : "REPROBADO");

            string mensaje = $"Nombre: {estudiante}\nFecha: {fecha}\n" +
                             $"Parcial 1: {notaParcial1:F2}\nParcial 2: {notaParcial2:F2}\n" +
                             $"Final: {notaFinal:F2}\nEstado: {estado}";

#pragma warning disable CS0618
            await DisplayAlert("Resultados", mensaje, "OK");
#pragma warning restore CS0618
        }

        private bool ValidarNota(string? input, out double nota)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                nota = 0;
                return false;
            }

            input = input.Replace(',', '.');

            if (double.TryParse(input, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out nota))
            {
                if (nota >= 0 && nota <= 10) return true;
            }
            return false;
        }
    }
}