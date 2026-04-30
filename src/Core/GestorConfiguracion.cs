using Newtonsoft.Json;
using System;
using System.IO;

namespace TSqlFormatter.Core
{
    /// <summary>
    /// Administra la carga y guardado de la configuración del formateador.
    /// Implementa configuración híbrida: la configuración del proyecto tiene prioridad sobre la personal.
    /// </summary>
    public class GestorConfiguracion
    {
        private const string NombreArchivoConfigProyecto = ".sqlformatter.json";
        private const string NombreCarpetaConfigPersonal = "T-SQL Formatter";
        private const string NombreArchivoConfigPersonal = "settings.json";

        /// <summary>
        /// Obtiene la ruta al archivo de configuración personal.
        /// </summary>
        public static string RutaConfigPersonal => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            NombreCarpetaConfigPersonal,
            NombreArchivoConfigPersonal);

        /// <summary>
        /// Carga la configuración usando el enfoque híbrido.
        /// La configuración del proyecto tiene prioridad sobre la personal.
        /// </summary>
        /// <param name="rutaProyecto">La ruta al directorio del proyecto.</param>
        /// <returns>La configuración cargada, o la predeterminada si no se encuentra ninguna.</returns>
        public ConfiguracionFormateador CargarConfiguracion(string? rutaProyecto = null)
        {
            // Intentar primero la configuración del proyecto
            if (!string.IsNullOrEmpty(rutaProyecto))
            {
                var rutaConfigProyecto = Path.Combine(rutaProyecto, NombreArchivoConfigProyecto);
                if (File.Exists(rutaConfigProyecto))
                {
                    var configuracion = CargarDesdeArchivo(rutaConfigProyecto);
                    if (configuracion != null) return configuracion;
                }
            }

            // Recurrir a la configuración personal
            if (File.Exists(RutaConfigPersonal))
            {
                var configuracion = CargarDesdeArchivo(RutaConfigPersonal);
                if (configuracion != null) return configuracion;
            }

            // Devolver la configuración predeterminada
            return ConfiguracionFormateador.Predeterminado;
        }

        /// <summary>
        /// Guarda la configuración en el archivo de configuración personal.
        /// </summary>
        /// <param name="configuracion">La configuración a guardar.</param>
        public void GuardarConfigPersonal(ConfiguracionFormateador configuracion)
        {
            var directorio = Path.GetDirectoryName(RutaConfigPersonal);
            if (!string.IsNullOrEmpty(directorio) && !Directory.Exists(directorio))
            {
                Directory.CreateDirectory(directorio);
            }

            GuardarEnArchivo(configuracion, RutaConfigPersonal);
        }

        /// <summary>
        /// Guarda la configuración en el archivo de configuración del proyecto.
        /// </summary>
        /// <param name="configuracion">La configuración a guardar.</param>
        /// <param name="rutaProyecto">La ruta del directorio del proyecto.</param>
        public void GuardarConfigProyecto(ConfiguracionFormateador configuracion, string rutaProyecto)
        {
            var rutaConfigProyecto = Path.Combine(rutaProyecto, NombreArchivoConfigProyecto);
            GuardarEnArchivo(configuracion, rutaConfigProyecto);
        }

        private ConfiguracionFormateador? CargarDesdeArchivo(string ruta)
        {
            try
            {
                var json = File.ReadAllText(ruta);
                return JsonConvert.DeserializeObject<ConfiguracionFormateador>(json);
            }
            catch
            {
                return null;
            }
        }

        private void GuardarEnArchivo(ConfiguracionFormateador configuracion, string ruta)
        {
            var json = JsonConvert.SerializeObject(configuracion, Formatting.Indented);
            File.WriteAllText(ruta, json);
        }
    }
}
