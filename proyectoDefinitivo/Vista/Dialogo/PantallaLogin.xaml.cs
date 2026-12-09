// =========================================================================
// LÓGICA C# DE PANTALLA LOGIN (VALIDACIÓN + DIÁLOGO MAHAPPS + NAVEGACIÓN)
// =========================================================================
// QUÉ HACE ESTE ARCHIVO:
//   1. Hereda de MetroWindow (MahApps.Metro) en lugar de Window normal.
//   2. Recibe la ventana principal (MainWindow) por Inyección de Dependencias en el constructor.
//   3. En btnLogin_Click:
//      - Si el correo o la contraseña están vacíos, muestra un diálogo modal moderno
//        integrado en la ventana usando await this.ShowMessageAsync(...).
//      - Si están rellenos, asigna MainWindow como ventana principal de la app,
//        la muestra (_mainWindow.Show()) y cierra el login (this.Close()).
// =========================================================================

using di.proyecto.clase._2026.Servicios;
using di.proyecto.clase._2026.Servicios.Interfaces;
using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using System;
using System.Windows;

namespace proyectoDefinitivo.Vista.Dialogo
{
    public partial class PantallaLogin : MetroWindow
    {
        private readonly MainWindow _mainWindow;
        private readonly Func<olvidarContraseña> _olvidarContraseñaFactory;
        private readonly Func<registro> _registroFactory;
        private readonly Func<MainWindow> _mainWindowFactory;
        private readonly IUsuarioServicio _usuarioServicio;

        // Constructor con Inyección de Dependencias (recibe MainWindow desde App.xaml.cs)
        // Asegúrate de añadir los dos "Func<...>" dentro de estos paréntesis

        private readonly UsuarioSesion _usuarioSesion;

        public PantallaLogin(
            Func<MainWindow> mainWindowFactory,
            Func<olvidarContraseña> olvidarContraseñaFactory,
            Func<registro> registroFactory,
            IUsuarioServicio usuarioServicio,
            UsuarioSesion usuarioSesion)
        {
            InitializeComponent();
            _mainWindowFactory = mainWindowFactory;
            _olvidarContraseñaFactory = olvidarContraseñaFactory;
            _registroFactory = registroFactory;
            _usuarioServicio = usuarioServicio;
            _usuarioSesion = usuarioSesion;
        }

        // Evento Click asíncrono del botón "Iniciar Sesión"
        private async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string correo = txtcorreo.Text;
            string claveAcceso = passClaveAcceso.Password;

            if (string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(claveAcceso))
            {
                await this.ShowMessageAsync("Error de inicio de sesión", "Por favor, ingrese su correo y contraseña.");
                return;
            }

            var usuario = await _usuarioServicio.LoginAsync(correo, claveAcceso);

            if (usuario != null)
            {
                _usuarioSesion.UsuarioActual = usuario;   // guardar la sesión

                MainWindow mainWindow = _mainWindowFactory();
                Application.Current.MainWindow = mainWindow;
                mainWindow.Show();
                this.Close();
            }
            else
            {
                await this.ShowMessageAsync("Error de inicio de sesión", "Correo o contraseña incorrectos.");
            }
        }

        private void btnOlvidarContraseña_Click(object sender, RoutedEventArgs e)
        {
            olvidarContraseña pantallaolvidarContraseña = _olvidarContraseñaFactory();
            Application.Current.MainWindow = pantallaolvidarContraseña;
            pantallaolvidarContraseña.Show();
            this.Close();
        }

        private void Registrobtn_Click(object sender, RoutedEventArgs e)
        {
            registro pantallaregistro = _registroFactory();
            Application.Current.MainWindow = pantallaregistro;
            pantallaregistro.Show();
            this.Close();
        }
    }
}
