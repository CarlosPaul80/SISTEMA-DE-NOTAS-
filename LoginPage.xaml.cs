namespace NOTAS_ESTUDIANTE
{
    public partial class LoginPage : ContentPage
    {
        // Los vectores paralelos exigidos
        private readonly string[] user = { "Carlos", "Ana", "Jose" };
        private readonly string[] pass = { "carlos123", "ana123", "jose123" };

        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object? sender, EventArgs e)
        {
            string inputUser = EntryUsuario.Text?.Trim() ?? "";
            string inputPass = EntryPassword.Text?.Trim() ?? "";

            bool accesoConcedido = false;

            // Búsqueda lineal en los vectores
            for (int i = 0; i < user.Length; i++)
            {
                if (user[i] == inputUser && pass[i] == inputPass)
                {
                    accesoConcedido = true;
                    break;
                }
            }

            if (accesoConcedido)
            {
                // Corrección para versiones nuevas de MAUI. Cambiamos la página de la ventana actual.
                Application.Current!.Windows[0].Page = new NavigationPage(new MainPage(inputUser));
            }
            else
            {
                await DisplayAlert("Acceso Denegado", "Usuario o contraseña incorrectos.", "OK");
                EntryPassword.Text = string.Empty;
            }
        }
    }
}