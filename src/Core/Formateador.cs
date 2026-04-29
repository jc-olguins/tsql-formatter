using System;
using System.Collections.Generic;
using System.Linq;
using TSqlFormatter.Core.Logging;
using TSqlFormatter.Core.Parser;
using TSqlFormatter.Core.Rules;

namespace TSqlFormatter.Core
{
    /// <summary>
    /// Punto de entrada principal para las operaciones de formato de T-SQL.
    /// </summary>
    public class Formateador
    {
        private readonly AnalizadorSql _analizador;
        private readonly ConfiguracionFormateador _configuracion;
        private readonly Registrador _registrador;

        /// <summary>
        /// Crea un nuevo Formateador con la configuración predeterminada.
        /// </summary>
        public Formateador() : this(ConfiguracionFormateador.Predeterminado)
        {
        }

        /// <summary>
        /// Crea un nuevo Formateador con la configuración especificada.
        /// </summary>
        /// <param name="configuracion">La configuración del formateador a usar.</param>
        public Formateador(ConfiguracionFormateador configuracion)
        {
            _configuracion = configuracion ?? throw new ArgumentNullException(nameof(configuracion));
            _analizador = new AnalizadorSql();
            _registrador = Registrador.Instancia;
        }

        /// <summary>
        /// Formatea la cadena T-SQL dada según las reglas configuradas.
        /// </summary>
        /// <param name="sql">La cadena T-SQL a formatear.</param>
        /// <returns>La cadena T-SQL formateada, o la original si el análisis falla. Devuelve nulo si la entrada es nula.</returns>
        public string? Formatear(string? sql)
        {
            var resultado = FormatearConDetalles(sql);
            return resultado.SqlFormateado;
        }

        /// <summary>
        /// Formatea la cadena T-SQL dada y devuelve un resultado detallado.
        /// </summary>
        /// <param name="sql">La cadena T-SQL a formatear.</param>
        /// <returns>Un ResultadoFormateador con el SQL formateado y los posibles errores.</returns>
        public ResultadoFormateador FormatearConDetalles(string? sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
            {
                _registrador.Depurar("Formatear fue llamado con SQL vacío o de solo espacios");
                return ResultadoFormateador.Exitoso(sql);
            }

            try
            {
                _registrador.Depurar($"Iniciando operación de formato ({sql!.Length} caracteres)");

                // Analizar el SQL
                var resultadoAnalisis = _analizador.AnalizarConResultado(sql);

                // Si el análisis falló, devolver el SQL original con información del error
                if (!resultadoAnalisis.EsExitoso)
                {
                    var erroresSql = _analizador.ObtenerErroresSintaxis(sql);
                    var erroresFormateador = erroresSql.Select(e => new ErrorFormateador(
                        ObtenerMensajeAmigable(e.Mensaje),
                        e.Linea,
                        e.Columna,
                        TipoErrorFormateador.ErrorSintaxis)).ToList();

                    _registrador.Advertir($"Error al analizar el SQL: {erroresFormateador.Count} error(es)");
                    foreach (var error in erroresFormateador)
                    {
                        _registrador.Advertir($"  {error}");
                    }

                    return ResultadoFormateador.ErrorDeSintaxis(sql, erroresFormateador);
                }

                // Usar el visitante de formato para generar la salida formateada
                var visitante = new VisitanteFormateado(_configuracion);
                resultadoAnalisis.Fragmento!.Accept(visitante);

                var formateado = visitante.ObtenerSqlFormateado();
                _registrador.Informar($"Operación de formato completada exitosamente ({formateado.Length} caracteres en la salida)");

                return ResultadoFormateador.Exitoso(formateado);
            }
            catch (Exception ex)
            {
                _registrador.Error("Error inesperado durante el formato", ex);
                return ResultadoFormateador.DesdeExcepcion(sql, ex);
            }
        }

        /// <summary>
        /// Formatea la cadena T-SQL dada y devuelve un resultado detallado (método heredado).
        /// </summary>
        /// <param name="sql">La cadena T-SQL a formatear.</param>
        /// <returns>Un ResultadoFormato con el SQL formateado y los posibles errores.</returns>
        [Obsolete("Use FormatearConDetalles en su lugar")]
        public ResultadoFormato FormatearConResultado(string sql)
        {
            if (string.IsNullOrWhiteSpace(sql))
            {
                return new ResultadoFormato(sql, true, null);
            }

            // Analizar el SQL
            var resultadoAnalisis = _analizador.AnalizarConResultado(sql);

            // Si el análisis falló, devolver el SQL original con información del error
            if (!resultadoAnalisis.EsExitoso)
            {
                var errores = _analizador.ObtenerErroresSintaxis(sql);
                return new ResultadoFormato(sql, false, errores);
            }

            // Usar el visitante de formato para generar la salida formateada
            var visitante = new VisitanteFormateado(_configuracion);
            resultadoAnalisis.Fragmento!.Accept(visitante);

            return new ResultadoFormato(visitante.ObtenerSqlFormateado(), true, null);
        }

        /// <summary>
        /// Comprueba si el SQL dado tiene errores de sintaxis.
        /// </summary>
        /// <param name="sql">La cadena T-SQL a comprobar.</param>
        /// <returns>Verdadero si el SQL tiene errores de sintaxis, falso en caso contrario.</returns>
        public bool TieneErroresSintaxis(string sql)
        {
            return _analizador.TieneErroresSintaxis(sql);
        }

        /// <summary>
        /// Obtiene los errores de sintaxis del SQL dado.
        /// </summary>
        /// <param name="sql">La cadena T-SQL a comprobar.</param>
        /// <returns>Una lista de errores de sintaxis.</returns>
        public IList<ErrorFormateador> ObtenerErroresSintaxis(string sql)
        {
            var erroresSql = _analizador.ObtenerErroresSintaxis(sql);
            return erroresSql.Select(e => new ErrorFormateador(
                ObtenerMensajeAmigable(e.Mensaje),
                e.Linea,
                e.Columna,
                TipoErrorFormateador.ErrorSintaxis)).ToList();
        }

        /// <summary>
        /// Convierte mensajes de error técnicos en mensajes amigables para el usuario.
        /// </summary>
        private string ObtenerMensajeAmigable(string mensajeTecnico)
        {
            // Patrones comunes de errores de sintaxis SQL y sus mensajes amigables
            if (mensajeTecnico.Contains("Incorrect syntax near"))
            {
                var coincidencia = System.Text.RegularExpressions.Regex.Match(
                    mensajeTecnico, @"Incorrect syntax near '([^']+)'");
                if (coincidencia.Success)
                {
                    return $"Error de sintaxis cerca de '{coincidencia.Groups[1].Value}'";
                }
            }

            if (mensajeTecnico.Contains("Unexpected end of file"))
            {
                return "El SQL está incompleto. Es posible que falten paréntesis de cierre o cláusulas";
            }

            if (mensajeTecnico.Contains("Missing"))
            {
                return mensajeTecnico.Replace("Missing", "Falta:");
            }

            if (mensajeTecnico.Contains("Expected"))
            {
                return mensajeTecnico.Replace("Expected", "Se esperaba:");
            }

            // Devolver el mensaje original si no coincide ningún patrón
            return mensajeTecnico;
        }
    }

    /// <summary>
    /// Representa el resultado de una operación de formato (clase heredada).
    /// </summary>
    [Obsolete("Use ResultadoFormateador en su lugar")]
    public class ResultadoFormato
    {
        /// <summary>
        /// Obtiene el SQL formateado (o el original si el formato falló).
        /// </summary>
        public string SqlFormateado { get; }

        /// <summary>
        /// Obtiene si el formato fue exitoso.
        /// </summary>
        public bool EsExitoso { get; }

        /// <summary>
        /// Obtiene los errores de sintaxis que impidieron el formato.
        /// </summary>
        public IList<ErrorSql>? Errores { get; }

        public ResultadoFormato(string sqlFormateado, bool esExitoso, IList<ErrorSql>? errores)
        {
            SqlFormateado = sqlFormateado;
            EsExitoso = esExitoso;
            Errores = errores;
        }
    }
}
