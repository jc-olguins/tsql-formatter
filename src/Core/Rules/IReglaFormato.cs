using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace TSqlFormatter.Core.Rules
{
    /// <summary>
    /// Interfaz para implementar reglas de formato.
    /// </summary>
    public interface IReglaFormato
    {
        /// <summary>
        /// Obtiene el nombre de esta regla de formato.
        /// </summary>
        string Nombre { get; }

        /// <summary>
        /// Obtiene la descripción de lo que hace esta regla.
        /// </summary>
        string Descripcion { get; }

        /// <summary>
        /// Obtiene o establece si esta regla está habilitada.
        /// </summary>
        bool EstaHabilitado { get; set; }

        /// <summary>
        /// Aplica esta regla de formato al fragmento SQL dado.
        /// </summary>
        /// <param name="fragmento">El fragmento SQL a formatear.</param>
        /// <param name="contexto">El contexto de formato.</param>
        void Aplicar(TSqlFragment fragmento, ContextoFormateado contexto);
    }
}
