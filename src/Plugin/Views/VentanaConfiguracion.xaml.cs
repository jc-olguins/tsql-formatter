using System.Windows;
using TSqlFormatter.Extension.ViewModels;

namespace TSqlFormatter.Extension.Views
{
    /// <summary>
    /// Lógica de interacción para VentanaConfiguracion.xaml
    /// </summary>
    public partial class VentanaConfiguracion : Window
    {
        private readonly ModeloVistaConfiguracion _modeloVista;

        public VentanaConfiguracion()
        {
            InitializeComponent();
            _modeloVista = new ModeloVistaConfiguracion();
            DataContext = _modeloVista;
            _modeloVista.SolicitarCierre += AlSolicitarCierre;
        }

        private void AlSolicitarCierre(object? sender, System.EventArgs e)
        {
            Close();
        }

        protected override void OnClosed(System.EventArgs e)
        {
            _modeloVista.SolicitarCierre -= AlSolicitarCierre;
            base.OnClosed(e);
        }
    }
}

