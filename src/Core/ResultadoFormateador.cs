using System.Collections.Generic;
using System.Linq;

namespace TSqlFormatter.Core
{
    /// <summary>
    /// Resultado de una operación de formato.
    /// </summary>
    public class ResultadoFormateador
    {
        /// <summary>
        /// Obtiene el SQL formateado, o el SQL original si el formato falló.
        /// Nulo si la entrada era nula.
        /// </summary>
        public string? SqlFormateado { get; }

        /// <summary>
        /// Obtiene si el formato fue exitoso.
        /// </summary>
        public bool EsExitoso { get; }

        /// <summary>
        /// Obtiene los errores ocurridos durante el formato.
        /// </summary>
        public IReadOnlyList<ErrorFormateador> Errores { get; }

        /// <summary>
        /// Obtiene las advertencias del proceso de formato.
        /// </summary>
        public IReadOnlyList<AdvertenciaFormateador> Advertencias { get; }

        /// <summary>
        /// Obtiene si hay algún error.
        /// </summary>
        public bool TieneErrores => Errores.Count > 0;

        /// <summary>
        /// Obtiene si hay alguna advertencia.
        /// </summary>
        public bool TieneAdvertencias => Advertencias.Count > 0;

        /// <summary>
        /// Obtiene un mensaje de error amigable para el usuario, o nulo si no hay errores.
        /// </summary>
        public string? MensajeError => TieneErrores
            ? string.Join("\n", Errores.Select(e => e.Mensaje))
            : null;

        private ResultadoFormateador(string? sqlFormateado, bool esExitoso,
            IEnumerable<ErrorFormateador>? errores = null,
            IEnumerable<AdvertenciaFormateador>? advertencias = null)
        {
            SqlFormateado = sqlFormateado;
            EsExitoso = esExitoso;
            Errores = (errores?.ToList() ?? new List<ErrorFormateador>()).AsReadOnly();
            Advertencias = (advertencias?.ToList() ?? new List<AdvertenciaFormateador>()).AsReadOnly();
        }

        /// <summary>
        /// Crea un resultado exitoso.
        /// </summary>
        public static ResultadoFormateador Exitoso(string? sqlFormateado, IEnumerable<AdvertenciaFormateador>? advertencias = null)
        {
            return new ResultadoFormateador(sqlFormateado, true, null, advertencias);
        }

        /// <summary>
        /// Crea un resultado fallido con errores de sintaxis.
        /// </summary>
        public static ResultadoFormateador ErrorDeSintaxis(string sqlOriginal, IEnumerable<ErrorFormateador> errores)
        {
            return new ResultadoFormateador(sqlOriginal, false, errores);
        }

        /// <summary>
        /// Crea un resultado fallido a partir de una excepción.
        /// </summary>
        public static ResultadoFormateador DesdeExcepcion(string? sqlOriginal, System.Exception ex)
        {
            var error = new ErrorFormateador(
                $"Se produjo un error durante el formato: {ex.Message}",
                0, 0, TipoErrorFormateador.ErrorInterno);
            return new ResultadoFormateador(sqlOriginal, false, new[] { error });
        }
    }

    /// <summary>
    /// Representa un error de formato.
    /// </summary>
    public class ErrorFormateador
    {
        /// <summary>
        /// Obtiene el mensaje de error.
        /// </summary>
        public string Mensaje { get; }

        /// <summary>
        /// Obtiene el número de línea donde ocurrió el error (base 1).
        /// </summary>
        public int Linea { get; }

        /// <summary>
        /// Obtiene el número de columna donde ocurrió el error (base 1).
        /// </summary>
        public int Columna { get; }

        /// <summary>
        /// Obtiene el tipo de error.
        /// </summary>
        public TipoErrorFormateador TipoError { get; }

        public ErrorFormateador(string mensaje, int linea, int columna, TipoErrorFormateador tipoError)
        {
            Mensaje = mensaje;
            Linea = linea;
            Columna = columna;
            TipoError = tipoError;
        }

        public override string ToString()
        {
            if (Linea > 0 && Columna > 0)
            {
                return $"Línea {Linea}, Columna {Columna}: {Mensaje}";
            }
            return Mensaje;
        }
    }

    /// <summary>
    /// Tipos de errores del formateador.
    /// </summary>
    public enum TipoErrorFormateador
    {
        /// <summary>
        /// Error de sintaxis SQL.
        /// </summary>
        ErrorSintaxis,

        /// <summary>
        /// Error interno del formateador.
        /// </summary>
        ErrorInterno
    }

    /// <summary>
    /// Representa una advertencia de formato.
    /// </summary>
    public class AdvertenciaFormateador
    {
        /// <summary>
        /// Obtiene el mensaje de advertencia.
        /// </summary>
        public string Mensaje { get; }

        /// <summary>
        /// Obtiene el número de línea donde aplica la advertencia (base 1).
        /// </summary>
        public int Linea { get; }

        public AdvertenciaFormateador(string mensaje, int linea = 0)
        {
            Mensaje = mensaje;
            Linea = linea;
        }

        public override string ToString()
        {
            if (Linea > 0)
            {
                return $"Línea {Linea}: {Mensaje}";
            }
            return Mensaje;
        }
    }
}
