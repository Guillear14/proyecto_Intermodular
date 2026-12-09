// =========================================================================
// LÓGICA C# DE MAINWINDOW (CERRAR SESIÓN Y VOLVER AL LOGIN)
// =========================================================================

using di.proyecto.clase._2026.Servicios;
using MahApps.Metro.Controls;
using proyectoDefinitivo.Vista.Dialogo;
using System.Windows;
using proyectoDefinitivo.Servicios;

namespace proyectoDefinitivo
{
    public partial class MainWindow : MetroWindow
    {
        private readonly Func<PantallaLogin> _loginFactory;
        private readonly UsuarioSesion _usuarioSesion;

        public MainWindow(Func<PantallaLogin> loginFactory,
            UsuarioSesion usuarioSesion)
        {
            InitializeComponent();
            _loginFactory = loginFactory;
            _usuarioSesion = usuarioSesion;
            txtBienvenida.Text = $"Bienvenido, {_usuarioSesion.UsuarioActual?.NomUsuario}";
        }



        private void MetroWindow_Loaded(object sender, RoutedEventArgs e)
        {
            TbUsuarioLogin.Text = $"{_usuarioSesion.UsuarioActual?.NomUsuario}";
        }

        private void Btmcerrarsesion_Click(object sender, RoutedEventArgs e)
        {
            PantallaLogin pantallaLogin = _loginFactory();
            Application.Current.MainWindow = pantallaLogin;
            pantallaLogin.Show();
            this.Close();
        }
    }
}
