using System.Text;

namespace TSqlFormatter.Core.Rules
{
    /// <summary>
    /// Objeto de contexto pasado a las reglas de formato durante el procesamiento.
    /// </summary>
    public class ContextoFormateado
    {
        /// <summary>
        /// Obtiene el StringBuilder usado para construir la salida formateada.
        /// </summary>
        public StringBuilder Salida { get; } = new StringBuilder();

        /// <summary>
        /// Obtiene o establece el nivel de sangría actual.
        /// </summary>
        public int NivelSangria { get; set; }

        /// <summary>
        /// Obtiene la configuración de esta operación de formato.
        /// </summary>
        public ConfiguracionFormateador Configuracion { get; }

        public ContextoFormateado(ConfiguracionFormateador configuracion)
        {
            Configuracion = configuracion;
        }

        /// <summary>
        /// Agrega la sangría actual a la salida.
        /// </summary>
        public void AgregarSangria()
        {
            for (int i = 0; i < NivelSangria; i++)
            {
                Salida.Append(Configuracion.UsarTabulacion ? "\t" : new string(' ', Configuracion.TamanoSangria));
            }
        }
    }
}
