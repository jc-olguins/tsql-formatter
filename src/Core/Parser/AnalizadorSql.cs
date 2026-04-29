using Microsoft.SqlServer.TransactSql.ScriptDom;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TSqlFormatter.Core.Parser
{
    /// <summary>
    /// Envoltorio para el analizador Microsoft.SqlServer.TransactSql.ScriptDom.
    /// </summary>
    public class AnalizadorSql
    {
        private readonly TSql160Parser _analizador;

        public AnalizadorSql()
        {
            _analizador = new TSql160Parser(initialQuotedIdentifiers: false);
        }

        /// <summary>
        /// Analiza la cadena T-SQL dada en un AST.
        /// </summary>
        /// <param name="sql">La cadena T-SQL a analizar.</param>
        /// <param name="errores">Los errores de análisis encontrados.</param>
        /// <returns>El TSqlFragment analizado, o nulo si el análisis falla.</returns>
        public TSqlFragment? Analizar(string sql, out IList<ParseError> errores)
        {
            using var lector = new StringReader(sql);
            var fragmento = _analizador.Parse(lector, out errores);
            return fragmento;
        }

        /// <summary>
        /// Analiza la cadena T-SQL dada y devuelve un resultado detallado.
        /// </summary>
        /// <param name="sql">La cadena T-SQL a analizar.</param>
        /// <returns>Un ResultadoAnalisis con el fragmento y los posibles errores.</returns>
        public ResultadoAnalisis AnalizarConResultado(string sql)
        {
            var fragmento = Analizar(sql, out var errores);
            return new ResultadoAnalisis(fragmento, errores, sql);
        }

        /// <summary>
        /// Comprueba si la cadena T-SQL dada tiene errores de sintaxis.
        /// </summary>
        /// <param name="sql">La cadena T-SQL a comprobar.</param>
        /// <returns>Verdadero si el SQL tiene errores de sintaxis, falso en caso contrario.</returns>
        public bool TieneErroresSintaxis(string sql)
        {
            Analizar(sql, out var errores);
            return errores.Count > 0;
        }

        /// <summary>
        /// Obtiene la lista de errores de sintaxis de la cadena T-SQL dada.
        /// </summary>
        /// <param name="sql">La cadena T-SQL a comprobar.</param>
        /// <returns>Una lista de mensajes de error.</returns>
        public IList<ErrorSql> ObtenerErroresSintaxis(string sql)
        {
            Analizar(sql, out var errores);
            return errores.Select(e => new ErrorSql(e)).ToList();
        }
    }

    /// <summary>
    /// Representa el resultado del análisis de una cadena T-SQL.
    /// </summary>
    public class ResultadoAnalisis
    {
        /// <summary>
        /// Obtiene el TSqlFragment analizado, o nulo si el análisis falló.
        /// </summary>
        public TSqlFragment? Fragmento { get; }

        /// <summary>
        /// Obtiene la lista de errores de análisis.
        /// </summary>
        public IList<ParseError> Errores { get; }

        /// <summary>
        /// Obtiene la cadena SQL original.
        /// </summary>
        public string SqlOriginal { get; }

        /// <summary>
        /// Obtiene si el análisis fue exitoso (sin errores).
        /// </summary>
        public bool EsExitoso => Errores.Count == 0 && Fragmento != null;

        /// <summary>
        /// Obtiene si el SQL tiene errores de sintaxis.
        /// </summary>
        public bool TieneErrores => Errores.Count > 0;

        /// <summary>
        /// Obtiene el guión como TSqlScript si fue analizado exitosamente.
        /// </summary>
        public TSqlScript? Guion => Fragmento as TSqlScript;

        public ResultadoAnalisis(TSqlFragment? fragmento, IList<ParseError> errores, string sqlOriginal)
        {
            Fragmento = fragmento;
            Errores = errores;
            SqlOriginal = sqlOriginal;
        }

        /// <summary>
        /// Obtiene todas las sentencias del guión analizado.
        /// </summary>
        /// <returns>Un enumerable de objetos TSqlStatement.</returns>
        public IEnumerable<TSqlStatement> ObtenerSentencias()
        {
            if (Guion == null) yield break;

            foreach (var lote in Guion.Batches)
            {
                foreach (var sentencia in lote.Statements)
                {
                    yield return sentencia;
                }
            }
        }

        /// <summary>
        /// Obtiene las sentencias de un tipo específico del guión analizado.
        /// </summary>
        /// <typeparam name="T">El tipo de sentencia a recuperar.</typeparam>
        /// <returns>Un enumerable de sentencias del tipo especificado.</returns>
        public IEnumerable<T> ObtenerSentencias<T>() where T : TSqlStatement
        {
            return ObtenerSentencias().OfType<T>();
        }
    }

    /// <summary>
    /// Representa un error de sintaxis SQL con información formateada.
    /// </summary>
    public class ErrorSql
    {
        /// <summary>
        /// Obtiene el número de línea donde ocurrió el error.
        /// </summary>
        public int Linea { get; }

        /// <summary>
        /// Obtiene el número de columna donde ocurrió el error.
        /// </summary>
        public int Columna { get; }

        /// <summary>
        /// Obtiene el mensaje de error.
        /// </summary>
        public string Mensaje { get; }

        /// <summary>
        /// Obtiene el número de error.
        /// </summary>
        public int NumeroError { get; }

        public ErrorSql(ParseError error)
        {
            Linea = error.Line;
            Columna = error.Column;
            Mensaje = error.Message;
            NumeroError = error.Number;
        }

        public override string ToString()
        {
            return $"Línea {Linea}, Columna {Columna}: {Mensaje}";
        }
    }
}
