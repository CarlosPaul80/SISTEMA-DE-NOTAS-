using Microsoft.Maui.Controls;

namespace NOTAS_ESTUDIANTE
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // Ya no asignamos MainPage aquí.
        }

        // Método moderno de MAUI para inicializar la ventana raíz
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new LoginPage()));
        }
    }
}