using Microsoft.SqlServer.TransactSql.ScriptDom;
using System.IO;
using ScriptDomFormatoPalabrasClave = Microsoft.SqlServer.TransactSql.ScriptDom.KeywordCasing;

namespace TSqlFormatter.Core.Parser
{
    /// <summary>
    /// Genera SQL formateado a partir de un AST TSqlFragment.
    /// </summary>
    public class GeneradorScriptSql
    {
        private readonly SqlScriptGeneratorOptions _opciones;

        public GeneradorScriptSql()
        {
            _opciones = CrearOpcionesPredeterminadas();
        }

        public GeneradorScriptSql(ConfiguracionFormateador configuracion)
        {
            _opciones = CrearOpcionesDesdeConfiguracion(configuracion);
        }

        /// <summary>
        /// Genera una cadena SQL a partir del fragmento dado usando las opciones configuradas.
        /// </summary>
        /// <param name="fragmento">El TSqlFragment del que se generará el SQL.</param>
        /// <returns>La cadena SQL generada.</returns>
        public string Generar(TSqlFragment fragmento)
        {
            var generador = new Sql160ScriptGenerator(_opciones);
            generador.GenerateScript(fragmento, out var sql);
            return sql;
        }

        /// <summary>
        /// Genera una cadena SQL en un TextWriter.
        /// </summary>
        /// <param name="fragmento">El TSqlFragment del que se generará el SQL.</param>
        /// <param name="escritor">El TextWriter donde se escribirá.</param>
        public void Generar(TSqlFragment fragmento, TextWriter escritor)
        {
            var generador = new Sql160ScriptGenerator(_opciones);
            generador.GenerateScript(fragmento, escritor);
        }

        private static SqlScriptGeneratorOptions CrearOpcionesPredeterminadas()
        {
            return new SqlScriptGeneratorOptions
            {
                KeywordCasing = ScriptDomFormatoPalabrasClave.Uppercase,
                IncludeSemicolons = true,
                NewLineBeforeFromClause = true,
                NewLineBeforeWhereClause = true,
                NewLineBeforeGroupByClause = true,
                NewLineBeforeHavingClause = true,
                NewLineBeforeOrderByClause = true,
                NewLineBeforeJoinClause = true,
                NewLineBeforeOutputClause = true,
                NewLineBeforeOffsetClause = true,
                NewLineBeforeOpenParenthesisInMultilineList = false,
                NewLineBeforeCloseParenthesisInMultilineList = false,
                MultilineInsertSourcesList = true,
                MultilineInsertTargetsList = true,
                MultilineSelectElementsList = true,
                MultilineSetClauseItems = true,
                MultilineViewColumnsList = true,
                MultilineWherePredicatesList = false,
                AlignClauseBodies = false,
                AlignColumnDefinitionFields = false,
                AlignSetClauseItem = false,
                AsKeywordOnOwnLine = false,
                IndentationSize = 4,
                IndentSetClause = true,
                IndentViewBody = true,
                SqlVersion = SqlVersion.Sql160
            };
        }

        private static SqlScriptGeneratorOptions CrearOpcionesDesdeConfiguracion(ConfiguracionFormateador configuracion)
        {
            var opciones = CrearOpcionesPredeterminadas();

            // Aplicar formato de palabras clave
            opciones.KeywordCasing = configuracion.FormatoPalabrasClave switch
            {
                FormatoPalabrasClave.Mayusculas => ScriptDomFormatoPalabrasClave.Uppercase,
                FormatoPalabrasClave.Minusculas => ScriptDomFormatoPalabrasClave.Lowercase,
                FormatoPalabrasClave.PascalCase => ScriptDomFormatoPalabrasClave.PascalCase,
                _ => ScriptDomFormatoPalabrasClave.Uppercase
            };

            // Aplicar configuración de sangría
            opciones.IndentationSize = configuracion.UsarTabulacion ? 1 : configuracion.TamanoSangria;

            // Aplicar configuración de líneas nuevas
            if (configuracion.NuevaLineaPorClausula)
            {
                opciones.NewLineBeforeFromClause = true;
                opciones.NewLineBeforeWhereClause = true;
                opciones.NewLineBeforeGroupByClause = true;
                opciones.NewLineBeforeHavingClause = true;
                opciones.NewLineBeforeOrderByClause = true;
            }

            // Aplicar configuración de JOIN
            opciones.NewLineBeforeJoinClause = configuracion.JoinEnLineaSeparada;

            // Configuración multilínea para posición de comas
            opciones.MultilineSelectElementsList = true;
            opciones.MultilineInsertSourcesList = true;
            opciones.MultilineInsertTargetsList = true;
            opciones.MultilineSetClauseItems = true;

            return opciones;
        }
    }
}
