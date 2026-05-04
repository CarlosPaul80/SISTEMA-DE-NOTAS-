using System;

namespace NOTAS_ESTUDIANTE
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        // 2. AGREGA EL SIGNO DE INTERROGACIÓN AL SENDER PARA CUMPLIR CON EL DELEGADO (CS8622)
        private async void OnCalcularClicked(object? sender, EventArgs e)
        {
            if (PickerEstudiantes.SelectedIndex == -1)
            {
                await DisplayAlert("Error", "Debe seleccionar un estudiante.", "OK");
                return;
            }

            // 3. MANEJA EL POSIBLE NULO DEL PICKER (CS8600)
            string estudiante = PickerEstudiantes.SelectedItem?.ToString() ?? "Desconocido";

            // 4. ELIMINA EL ARGUMENTO PROBLEMÁTICO DEL TOSTRING (CS1501)
            string fecha = (DatePickerFecha.Date ?? DateTime.Now).ToString("dd/MM/yyyy");

            if (!ValidarNota(EntrySeguimiento1.Text, out double seg1) ||
                !ValidarNota(EntryExamen1.Text, out double exa1) ||
                !ValidarNota(EntrySeguimiento2.Text, out double seg2) ||
                !ValidarNota(EntryExamen2.Text, out double exa2))
            {
                await DisplayAlertAsync("Error", "Ingrese valores numéricos válidos entre 0 y 10.", "OK");
                return;
            }

            double notaParcial1 = (seg1 * 0.3) + (exa1 * 0.2);
            double notaParcial2 = (seg2 * 0.3) + (exa2 * 0.2);
            double notaFinal = notaParcial1 + notaParcial2;

            string estado = "";
            if (notaFinal >= 7)
            {
                estado = "APROBADO";
            }
            else if (notaFinal >= 5 && notaFinal < 7)
            {
                estado = "COMPLEMENTARIO";
            }
            else
            {
                estado = "REPROBADO";
            }

            string mensaje = $"Nombre: {estudiante}\n" +
                             $"Fecha: {fecha}\n" +
                             $"Nota Parcial 1: {notaParcial1:F2}\n" +
                             $"Nota Parcial 2: {notaParcial2:F2}\n" +
                             $"Nota Final: {notaFinal:F2}\n" +
                             $"Estado: {estado}";

            await DisplayAlert("Resultados", mensaje, "OK");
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
                if (nota >= 0 && nota <= 10)
                {
                    return true;
                }
            }
            return false;
        }
    }
}