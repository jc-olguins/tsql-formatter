using System.Windows;
using TSqlFormatter.Extension.ViewModels;

namespace TSqlFormatter.Extension.Views
{
    /// <summary>
    /// Lógica de interacción para SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        private readonly SettingsViewModel _viewModel;

        public SettingsWindow()
        {
            InitializeComponent();
            _viewModel = new SettingsViewModel();
            DataContext = _viewModel;
            _viewModel.SolicitarCierre += AlSolicitarCierre;
        }

        private void AlSolicitarCierre(object? sender, System.EventArgs e)
        {
            Close();
        }

        protected override void OnClosed(System.EventArgs e)
        {
            _viewModel.SolicitarCierre -= AlSolicitarCierre;
            base.OnClosed(e);
        }
    }
}

