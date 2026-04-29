using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using System;
using System.ComponentModel.Design;
using TSqlFormatter.Core.Logging;
using TSqlFormatter.Extension.Views;
using Task = System.Threading.Tasks.Task;

namespace TSqlFormatter.Extension.Commands
{
    /// <summary>
    /// Manejador del comando para abrir la ventana de configuración.
    /// </summary>
    internal sealed class ComandoConfiguracion
    {
        /// <summary>
        /// ID del comando.
        /// </summary>
        public const int CommandId = 0x0101;

        /// <summary>
        /// Grupo de menú del comando (GUID del conjunto de comandos).
        /// </summary>
        public static readonly Guid CommandSet = new Guid("b2c3d4e5-f6a7-8901-bcde-f12345678901");

        /// <summary>
        /// Paquete VS que proporciona este comando, no nulo.
        /// </summary>
        private readonly AsyncPackage _paquete;

        /// <summary>
        /// Instancia del registrador.
        /// </summary>
        private readonly Registrador _registrador;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="ComandoConfiguracion"/>.
        /// </summary>
        public ComandoConfiguracion(AsyncPackage package)
        {
            _paquete = package ?? throw new ArgumentNullException(nameof(package));
            _registrador = Registrador.Instancia;
            _registrador.Informar("ComandoConfiguracion inicializado");
        }

        /// <summary>
        /// Obtiene la instancia del comando.
        /// </summary>
        public static ComandoConfiguracion? Instancia { get; private set; }

        /// <summary>
        /// Obtiene el proveedor de servicios del paquete propietario.
        /// </summary>
        private IAsyncServiceProvider ProveedorServicios => _paquete;

        /// <summary>
        /// Ejecuta el comando de configuración.
        /// </summary>
        public void Ejecutar()
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            try
            {
                _registrador.Depurar("Abriendo ventana de configuración");
                var ventanaConfiguracion = new VentanaConfiguracion();
                ventanaConfiguracion.ShowDialog();
                _registrador.Depurar("Ventana de configuración cerrada");
            }
            catch (Exception ex)
            {
                _registrador.Error("Error al abrir la ventana de configuración", ex);
                VsShellUtilities.ShowMessageBox(
                    _paquete,
                    $"No se pudo abrir la pantalla de configuración:\n{ex.Message}\n\nConsulte el archivo de registro para más detalles.",
                    "T-SQL Formatter - Error",
                    OLEMSGICON.OLEMSGICON_CRITICAL,
                    OLEMSGBUTTON.OLEMSGBUTTON_OK,
                    OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
            }
        }
    }
}

