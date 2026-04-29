using EnvDTE;
using EnvDTE80;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using System;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using TSqlFormatter.Core;
using TSqlFormatter.Core.Logging;
using Task = System.Threading.Tasks.Task;

namespace TSqlFormatter.Extension.Commands
{
    /// <summary>
    /// Manejador del comando para formatear SQL.
    /// </summary>
    internal sealed class ComandoFormatearSql
    {
        /// <summary>
        /// ID del comando.
        /// </summary>
        public const int CommandId = 0x0100;

        /// <summary>
        /// Grupo de menú del comando (GUID del conjunto de comandos).
        /// </summary>
        public static readonly Guid CommandSet = new Guid("b2c3d4e5-f6a7-8901-bcde-f12345678901");

        /// <summary>
        /// Paquete VS que proporciona este comando, no nulo.
        /// </summary>
        private readonly AsyncPackage _paquete;

        /// <summary>
        /// Gestor de configuración.
        /// </summary>
        private readonly GestorConfiguracion _gestorConfiguracion;

        /// <summary>
        /// Instancia del registrador.
        /// </summary>
        private readonly Registrador _registrador;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="ComandoFormatearSql"/>.
        /// </summary>
        public ComandoFormatearSql(AsyncPackage package)
        {
            _paquete = package ?? throw new ArgumentNullException(nameof(package));
            _gestorConfiguracion = new GestorConfiguracion();
            _registrador = Registrador.Instancia;
            _registrador.Informar("ComandoFormatearSql inicializado");
        }

        /// <summary>
        /// Obtiene la instancia del comando.
        /// </summary>
        public static ComandoFormatearSql? Instancia { get; private set; }

        /// <summary>
        /// Obtiene el proveedor de servicios del paquete propietario.
        /// </summary>
        private IAsyncServiceProvider ProveedorServicios => _paquete;

        /// <summary>
        /// Ejecuta el comando de formato.
        /// </summary>
        public void Ejecutar()
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            try
            {
                _registrador.Depurar("Comando de formato ejecutado");

                // Recargar configuración por si cambió
                var configuracion = _gestorConfiguracion.CargarConfiguracion();
                var formateador = new Formateador(configuracion);

                // Obtener el servicio DTE
                var dte = Package.GetGlobalService(typeof(DTE)) as DTE2;
                if (dte?.ActiveDocument == null)
                {
                    _registrador.Advertir("No se encontró documento activo");
                    MostrarMensaje("No hay ningún documento activo", "T-SQL Formatter", OLEMSGICON.OLEMSGICON_WARNING);
                    return;
                }

                var textDocument = dte.ActiveDocument.Object("TextDocument") as TextDocument;
                if (textDocument == null)
                {
                    _registrador.Advertir("No se puede acceder al documento de texto");
                    MostrarMensaje("No se puede acceder al documento de texto", "T-SQL Formatter", OLEMSGICON.OLEMSGICON_WARNING);
                    return;
                }

                string sqlAFormatear;
                EditPoint puntoInicio;
                EditPoint puntoFin;
                bool tieneSeleccion = false;

                // Comprobar si hay una selección
                var seleccion = dte.ActiveDocument.Selection as TextSelection;
                if (seleccion != null && !seleccion.IsEmpty)
                {
                    // Formatear solo la selección
                    sqlAFormatear = seleccion.Text;
                    puntoInicio = seleccion.TopPoint.CreateEditPoint();
                    puntoFin = seleccion.BottomPoint.CreateEditPoint();
                    tieneSeleccion = true;
                    _registrador.Depurar($"Formateando selección ({sqlAFormatear.Length} caracteres)");
                }
                else
                {
                    // Formatear el documento completo
                    puntoInicio = textDocument.StartPoint.CreateEditPoint();
                    puntoFin = textDocument.EndPoint.CreateEditPoint();
                    sqlAFormatear = puntoInicio.GetText(puntoFin);
                    _registrador.Depurar($"Formateando documento completo ({sqlAFormatear.Length} caracteres)");
                }

                if (string.IsNullOrWhiteSpace(sqlAFormatear))
                {
                    _registrador.Informar("No hay SQL para formatear (contenido vacío)");
                    MostrarMensaje("No hay SQL para formatear", "T-SQL Formatter", OLEMSGICON.OLEMSGICON_INFO);
                    return;
                }

                // Formatear el SQL con resultado detallado
                var resultado = formateador.FormatearConDetalles(sqlAFormatear);

                if (!resultado.EsExitoso)
                {
                    // Mostrar mensaje de error de sintaxis
                    var mensajeError = ConstruirMensajeError(resultado);
                    _registrador.Advertir($"Formato fallido: {resultado.Errores.Count} error(es)");
                    MostrarMensaje(mensajeError, "T-SQL Formatter - Error de sintaxis", OLEMSGICON.OLEMSGICON_WARNING);
                    return;
                }

                // Reemplazar el texto
                if (tieneSeleccion)
                {
                    seleccion!.Delete();
                    seleccion.Insert(resultado.SqlFormateado);
                }
                else
                {
                    puntoInicio.ReplaceText(puntoFin, resultado.SqlFormateado, (int)vsEPReplaceTextOptions.vsEPReplaceTextAutoformat);
                }

                _registrador.Informar("Formato completado exitosamente");
            }
            catch (Exception ex)
            {
                _registrador.Error("Error inesperado durante el comando de formato", ex);
                MostrarMensaje(
                    $"Se produjo un error inesperado:\n{ex.Message}\n\nConsulte el archivo de registro para más detalles.",
                    "T-SQL Formatter - Error",
                    OLEMSGICON.OLEMSGICON_CRITICAL);
            }
        }

        /// <summary>
        /// Construye un mensaje de error amigable a partir del resultado del formateador.
        /// </summary>
        private string ConstruirMensajeError(ResultadoFormateador resultado)
        {
            var sb = new StringBuilder();
            sb.AppendLine("El SQL tiene errores de sintaxis y no se puede formatear.");
            sb.AppendLine();

            var erroresAMostrar = resultado.Errores.Take(5).ToList();
            foreach (var error in erroresAMostrar)
            {
                if (error.Linea > 0)
                {
                    sb.AppendLine($"  Línea {error.Linea}, Columna {error.Columna}: {error.Mensaje}");
                }
                else
                {
                    sb.AppendLine($"  {error.Mensaje}");
                }
            }

            if (resultado.Errores.Count > 5)
            {
                sb.AppendLine($"  ...y {resultado.Errores.Count - 5} error(es) más");
            }

            sb.AppendLine();
            sb.AppendLine("Corrija los errores de sintaxis e inténtelo de nuevo.");

            return sb.ToString();
        }

        /// <summary>
        /// Muestra un cuadro de mensaje.
        /// </summary>
        private void MostrarMensaje(string mensaje, string titulo, OLEMSGICON icono)
        {
            VsShellUtilities.ShowMessageBox(
                _paquete,
                mensaje,
                titulo,
                icono,
                OLEMSGBUTTON.OLEMSGBUTTON_OK,
                OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
        }
    }
}
    /// <summary>
    /// Manejador del comando para formatear SQL.
    /// </summary>
    internal sealed class ComandoFormatearSql
    {
        /// <summary>
        /// ID del comando.
        /// </summary>
        public const int CommandId = 0x0100;

        /// <summary>
        /// Grupo de menú del comando (GUID del conjunto de comandos).
        /// </summary>
        public static readonly Guid CommandSet = new Guid("b2c3d4e5-f6a7-8901-bcde-f12345678901");

        /// <summary>
        /// Paquete VS que proporciona este comando, no nulo.
        /// </summary>
        private readonly AsyncPackage _package;

        /// <summary>
        /// Gestor de configuración.
        /// </summary>
        private readonly GestorConfiguracion _gestorConfiguracion;

        /// <summary>
        /// Instancia del registrador.
        /// </summary>
        private readonly Registrador _registrador;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="ComandoFormatearSql"/>.
        /// </summary>
        public ComandoFormatearSql(AsyncPackage package)
        {
            _package = package ?? throw new ArgumentNullException(nameof(package));
            _gestorConfiguracion = new GestorConfiguracion();
            _registrador = Registrador.Instancia;
            _registrador.Informar("ComandoFormatearSql inicializado");
        }

        /// <summary>
        /// Obtiene la instancia del comando.
        /// </summary>
        public static ComandoFormatearSql? Instance { get; private set; }

        /// <summary>
        /// Obtiene el proveedor de servicios del paquete propietario.
        /// </summary>
        private IAsyncServiceProvider ServiceProvider => _package;

        /// <summary>
        /// Ejecuta el comando de formato.
        /// </summary>
        public void Execute()
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            try
            {
                _registrador.Depurar("Comando de formato ejecutado");

                // Recargar configuración por si cambió
                var configuracion = _gestorConfiguracion.CargarConfiguracion();
                var formateador = new Formateador(configuracion);

                // Obtener el servicio DTE
                var dte = Package.GetGlobalService(typeof(DTE)) as DTE2;
                if (dte?.ActiveDocument == null)
                {
                    _registrador.Advertir("No se encontró documento activo");
                    ShowMessage("No hay ningún documento activo", "T-SQL Formatter", OLEMSGICON.OLEMSGICON_WARNING);
                    return;
                }

                var textDocument = dte.ActiveDocument.Object("TextDocument") as TextDocument;
                if (textDocument == null)
                {
                    _registrador.Advertir("No se puede acceder al documento de texto");
                    ShowMessage("No se puede acceder al documento de texto", "T-SQL Formatter", OLEMSGICON.OLEMSGICON_WARNING);
                    return;
                }

                string sqlAFormatear;
                EditPoint puntoInicio;
                EditPoint puntoFin;
                bool tieneSeleccion = false;

                // Comprobar si hay una selección
                var seleccion = dte.ActiveDocument.Selection as TextSelection;
                if (seleccion != null && !seleccion.IsEmpty)
                {
                    // Formatear solo la selección
                    sqlAFormatear = seleccion.Text;
                    puntoInicio = seleccion.TopPoint.CreateEditPoint();
                    puntoFin = seleccion.BottomPoint.CreateEditPoint();
                    tieneSeleccion = true;
                    _registrador.Depurar($"Formateando selección ({sqlAFormatear.Length} caracteres)");
                }
                else
                {
                    // Formatear el documento completo
                    puntoInicio = textDocument.StartPoint.CreateEditPoint();
                    puntoFin = textDocument.EndPoint.CreateEditPoint();
                    sqlAFormatear = puntoInicio.GetText(puntoFin);
                    _registrador.Depurar($"Formateando documento completo ({sqlAFormatear.Length} caracteres)");
                }

                if (string.IsNullOrWhiteSpace(sqlAFormatear))
                {
                    _registrador.Informar("No hay SQL para formatear (contenido vacío)");
                    ShowMessage("No hay SQL para formatear", "T-SQL Formatter", OLEMSGICON.OLEMSGICON_INFO);
                    return;
                }

                // Formatear el SQL con resultado detallado
                var resultado = formateador.FormatearConDetalles(sqlAFormatear);

                if (!resultado.EsExitoso)
                {
                    // Mostrar mensaje de error de sintaxis
                    var mensajeError = ConstruirMensajeError(resultado);
                    _registrador.Advertir($"Formato fallido: {resultado.Errores.Count} error(es)");
                    ShowMessage(mensajeError, "T-SQL Formatter - Error de sintaxis", OLEMSGICON.OLEMSGICON_WARNING);
                    return;
                }

                // Reemplazar el texto
                if (tieneSeleccion)
                {
                    seleccion!.Delete();
                    seleccion.Insert(resultado.SqlFormateado);
                }
                else
                {
                    puntoInicio.ReplaceText(puntoFin, resultado.SqlFormateado, (int)vsEPReplaceTextOptions.vsEPReplaceTextAutoformat);
                }

                _registrador.Informar("Formato completado exitosamente");
            }
            catch (Exception ex)
            {
                _registrador.Error("Error inesperado durante el comando de formato", ex);
                ShowMessage(
                    $"Se produjo un error inesperado:\n{ex.Message}\n\nConsulte el archivo de registro para más detalles.",
                    "T-SQL Formatter - Error",
                    OLEMSGICON.OLEMSGICON_CRITICAL);
            }
        }

        /// <summary>
        /// Construye un mensaje de error amigable a partir del resultado del formateador.
        /// </summary>
        private string ConstruirMensajeError(ResultadoFormateador resultado)
        {
            var sb = new StringBuilder();
            sb.AppendLine("El SQL tiene errores de sintaxis y no se puede formatear.");
            sb.AppendLine();

            var erroresAMostrar = resultado.Errores.Take(5).ToList();
            foreach (var error in erroresAMostrar)
            {
                if (error.Linea > 0)
                {
                    sb.AppendLine($"  Línea {error.Linea}, Columna {error.Columna}: {error.Mensaje}");
                }
                else
                {
                    sb.AppendLine($"  {error.Mensaje}");
                }
            }

            if (resultado.Errores.Count > 5)
            {
                sb.AppendLine($"  ...y {resultado.Errores.Count - 5} error(es) más");
            }

            sb.AppendLine();
            sb.AppendLine("Corrija los errores de sintaxis e inténtelo de nuevo.");

            return sb.ToString();
        }

        /// <summary>
        /// Muestra un cuadro de mensaje.
        /// </summary>
        private void ShowMessage(string message, string title, OLEMSGICON icon)
        {
            VsShellUtilities.ShowMessageBox(
                _package,
                message,
                title,
                icon,
                OLEMSGBUTTON.OLEMSGBUTTON_OK,
                OLEMSGDEFBUTTON.OLEMSGDEFBUTTON_FIRST);
        }
    }
}

