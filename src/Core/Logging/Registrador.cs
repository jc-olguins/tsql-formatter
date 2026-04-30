using System;
using System.IO;

namespace TSqlFormatter.Core.Logging
{
    /// <summary>
    /// Niveles de registro para el registrador.
    /// </summary>
    public enum NivelRegistro
    {
        Depuracion,
        Informacion,
        Advertencia,
        Error
    }

    /// <summary>
    /// Registrador simple basado en archivo para T-SQL Formatter.
    /// </summary>
    public class Registrador
    {
        private static readonly Lazy<Registrador> _instancia = new Lazy<Registrador>(() => new Registrador());
        private readonly string _rutaArchivoRegistro;
        private readonly object _bloqueo = new object();
        private NivelRegistro _nivelMinimo = NivelRegistro.Informacion;

        /// <summary>
        /// Obtiene la instancia singleton del registrador.
        /// </summary>
        public static Registrador Instancia => _instancia.Value;

        private Registrador()
        {
            var carpetaRegistro = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "T-SQL Formatter",
                "Logs");

            if (!Directory.Exists(carpetaRegistro))
            {
                Directory.CreateDirectory(carpetaRegistro);
            }

            _rutaArchivoRegistro = Path.Combine(carpetaRegistro, $"tsqlformatter_{DateTime.Now:yyyyMMdd}.log");
        }

        /// <summary>
        /// Obtiene o establece el nivel mínimo de registro.
        /// </summary>
        public NivelRegistro NivelMinimo
        {
            get => _nivelMinimo;
            set => _nivelMinimo = value;
        }

        /// <summary>
        /// Registra un mensaje de depuración.
        /// </summary>
        public void Depurar(string mensaje) => Registrar(NivelRegistro.Depuracion, mensaje);

        /// <summary>
        /// Registra un mensaje informativo.
        /// </summary>
        public void Informar(string mensaje) => Registrar(NivelRegistro.Informacion, mensaje);

        /// <summary>
        /// Registra un mensaje de advertencia.
        /// </summary>
        public void Advertir(string mensaje) => Registrar(NivelRegistro.Advertencia, mensaje);

        /// <summary>
        /// Registra un mensaje de error.
        /// </summary>
        public void Error(string mensaje) => Registrar(NivelRegistro.Error, mensaje);

        /// <summary>
        /// Registra una excepción.
        /// </summary>
        public void Error(string mensaje, Exception ex)
        {
            Registrar(NivelRegistro.Error, $"{mensaje}: {ex.GetType().Name} - {ex.Message}");
            Registrar(NivelRegistro.Depuracion, ex.StackTrace ?? "No hay traza de pila disponible");
        }

        private void Registrar(NivelRegistro nivel, string mensaje)
        {
            if (nivel < _nivelMinimo) return;

            var entradaRegistro = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{nivel}] {mensaje}";

            lock (_bloqueo)
            {
                try
                {
                    File.AppendAllText(_rutaArchivoRegistro, entradaRegistro + Environment.NewLine);
                }
                catch
                {
                    // Fallo silencioso si el registro falla — no se quiere bloquear la aplicación
                }
            }
        }

        /// <summary>
        /// Obtiene la ruta al archivo de registro actual.
        /// </summary>
        public string RutaArchivoRegistro => _rutaArchivoRegistro;
    }
}
