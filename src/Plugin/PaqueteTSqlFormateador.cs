using EnvDTE;
using EnvDTE80;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.CommandBars;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using System;
using System.Runtime.InteropServices;
using System.Threading;
using TSqlFormatter.Core.Logging;
using Task = System.Threading.Tasks.Task;

namespace TSqlFormatter.Extension
{
    /// <summary>
    /// This is the class that implements the package exposed by this assembly.
    /// </summary>
    [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
    [Guid(CadenaGuidPaquete)]
    [ProvideAutoLoad(VSConstants.UICONTEXT.ShellInitialized_string, PackageAutoLoadFlags.BackgroundLoad)]
    [ProvideAutoLoad(VSConstants.UICONTEXT.NoSolution_string, PackageAutoLoadFlags.BackgroundLoad)]
    public sealed class PaqueteTSqlFormateador : AsyncPackage
    {
        /// <summary>
        /// PaqueteTSqlFormateador GUID string.
        /// </summary>
        public const string CadenaGuidPaquete = "a1b2c3d4-e5f6-7890-abcd-ef1234567890";

        private DTE2? _dte;
        private Commands.ComandoFormatearSql? _comandoFormatear;
        private Commands.ComandoConfiguracion? _comandoConfiguracion;

        /// <summary>
        /// Initializes a new instance of the <see cref="PaqueteTSqlFormateador"/> class.
        /// </summary>
        public PaqueteTSqlFormateador()
        {
        }

        #region Package Members

        /// <summary>
        /// Initialization of the package; this method is called right after the package is sited.
        /// </summary>
        protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
        {
            await this.JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);

            try
            {
                Registrador.Instancia.Informar("PaqueteTSqlFormateador inicializando...");

                _dte = await GetServiceAsync(typeof(DTE)) as DTE2;
                if (_dte == null)
                {
                    Registrador.Instancia.Error("No se pudo obtener el servicio DTE");
                    return;
                }

                // Inicializar comandos usando CommandBars de DTE
                await InitializeMenusAsync();

                Registrador.Instancia.Informar("PaqueteTSqlFormateador inicializado correctamente");
            }
            catch (Exception ex)
            {
                Registrador.Instancia.Error("Error al inicializar PaqueteTSqlFormateador", ex);
            }
        }

        private async Task InitializeMenusAsync()
        {
            await this.JoinableTaskFactory.SwitchToMainThreadAsync();

            try
            {
                // Obtener el menú Herramientas
                var commandBars = _dte!.CommandBars as CommandBars;
                if (commandBars == null)
                {
                    Registrador.Instancia.Error("No se pudo obtener CommandBars");
                    return;
                }

                var menuBar = commandBars["MenuBar"];
                CommandBarPopup? menuHerramientas = null;

                // Buscar el menú Herramientas (intentar múltiples nombres para localización)
                foreach (CommandBarControl control in menuBar.Controls)
                {
                    if (control.Caption.Contains("Tools") || control.Caption.Contains("Herramientas"))
                    {
                        menuHerramientas = control as CommandBarPopup;
                        break;
                    }
                }

                if (menuHerramientas == null)
                {
                    Registrador.Instancia.Error("No se encontró el menú Herramientas");
                    return;
                }

                // Crear submenú T-SQL Formatter
                var popupFormateador = (CommandBarPopup)menuHerramientas.Controls.Add(
                    MsoControlType.msoControlPopup,
                    Type.Missing,
                    Type.Missing,
                    1,
                    true);
                popupFormateador.Caption = "T-SQL Formatter";

                // Agregar comando Formatear SQL
                var botonFormatear = (CommandBarButton)popupFormateador.Controls.Add(
                    MsoControlType.msoControlButton,
                    Type.Missing,
                    Type.Missing,
                    Type.Missing,
                    true);
                botonFormatear.Caption = "Formatear T-SQL";
                botonFormatear.TooltipText = "Formatea la consulta SQL actual";
                botonFormatear.Click += BotonFormatear_Click;

                // Agregar comando Configuración
                var botonConfiguracion = (CommandBarButton)popupFormateador.Controls.Add(
                    MsoControlType.msoControlButton,
                    Type.Missing,
                    Type.Missing,
                    Type.Missing,
                    true);
                botonConfiguracion.Caption = "Configuración...";
                botonConfiguracion.TooltipText = "Abrir configuración de T-SQL Formatter";
                botonConfiguracion.Click += BotonConfiguracion_Click;

                // Inicializar manejadores de comandos
                _comandoFormatear = new Commands.ComandoFormatearSql(this);
                _comandoConfiguracion = new Commands.ComandoConfiguracion(this);

                Registrador.Instancia.Informar("Menús creados correctamente");
            }
            catch (Exception ex)
            {
                Registrador.Instancia.Error("Error al crear los menús", ex);
            }
        }

        private void BotonFormatear_Click(CommandBarButton ctrl, ref bool cancelDefault)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            _comandoFormatear?.Ejecutar();
        }

        private void BotonConfiguracion_Click(CommandBarButton ctrl, ref bool cancelDefault)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            _comandoConfiguracion?.Ejecutar();
        }

        #endregion
    }
}
