// =========================================================================
// LÓGICA C# DE MAINWINDOW (CERRAR SESIÓN Y VOLVER AL LOGIN)
// =========================================================================

using di.proyecto.clase._2026.Servicios;
using MahApps.Metro.Controls;
using proyectoDefinitivo.Vista.Dialogo;
using System.Windows;
using System.Globalization;
using System.Windows.Threading;
using proyectoDefinitivo.Servicios;

namespace proyectoDefinitivo
{
    public partial class MainWindow : MetroWindow
    {
        private readonly Func<PantallaLogin> _loginFactory;
        private readonly UsuarioSesion _usuarioSesion;
        private readonly DispatcherTimer _reloj = new() { Interval = TimeSpan.FromSeconds(1) };

        public MainWindow(Func<PantallaLogin> loginFactory,
            UsuarioSesion usuarioSesion)
        {
            InitializeComponent();
            _loginFactory = loginFactory;
            _usuarioSesion = usuarioSesion;
            txtBienvenida.Text = $"Bienvenido, {_usuarioSesion.UsuarioActual?.NomUsuario}";
            ActualizarFechaHora();
            _reloj.Tick += (s, ev) => ActualizarFechaHora();
            _reloj.Start();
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
        private void ActualizarFechaHora()
        {
            var ahora = DateTime.Now;
            var es = new CultureInfo("es-ES");

            txtHora.Text = ahora.ToString("HH:mm:ss");
            txtFecha.Text = es.TextInfo.ToTitleCase(ahora.ToString("dddd, dd 'de' MMMM 'de' yyyy", es));
            // Ejemplo: "Miércoles, 09 De Diciembre De 2026"
        }
    }
}
