namespace TSqlFormatter.Core
{
    /// <summary>
    /// Configuración del formateador de T-SQL.
    /// </summary>
    public class ConfiguracionFormateador
    {
        /// <summary>
        /// Obtiene o establece si se usan tabulaciones para la sangría.
        /// </summary>
        public bool UsarTabulacion { get; set; } = true;

        /// <summary>
        /// Obtiene o establece el número de espacios por nivel de sangría (cuando no se usan tabulaciones).
        /// </summary>
        public int TamanoSangria { get; set; } = 4;

        /// <summary>
        /// Obtiene o establece el estilo de formato de palabras clave.
        /// </summary>
        public FormatoPalabrasClave FormatoPalabrasClave { get; set; } = FormatoPalabrasClave.Mayusculas;

        /// <summary>
        /// Obtiene o establece el estilo de posición de comas.
        /// </summary>
        public PosicionComa PosicionComa { get; set; } = PosicionComa.AntesDeColumna;

        /// <summary>
        /// Obtiene o establece si se añaden espacios alrededor de los operadores.
        /// </summary>
        public bool EspacioAlrededorOperadores { get; set; } = true;

        /// <summary>
        /// Obtiene o establece si se fuerza la palabra clave AS para los alias.
        /// </summary>
        public bool ForzarPalabraAs { get; set; } = true;

        /// <summary>
        /// Obtiene o establece si cada cláusula se coloca en una línea nueva.
        /// </summary>
        public bool NuevaLineaPorClausula { get; set; } = true;

        /// <summary>
        /// Obtiene o establece si los JOIN se colocan en líneas separadas.
        /// </summary>
        public bool JoinEnLineaSeparada { get; set; } = true;

        /// <summary>
        /// Crea la configuración predeterminada según la especificación del proyecto.
        /// </summary>
        public static ConfiguracionFormateador Predeterminado => new ConfiguracionFormateador();
    }

    /// <summary>
    /// Especifica las opciones de formato de palabras clave.
    /// </summary>
    public enum FormatoPalabrasClave
    {
        Mayusculas,
        Minusculas,
        PascalCase
    }

    /// <summary>
    /// Especifica las opciones de posición de comas.
    /// </summary>
    public enum PosicionComa
    {
        AntesDeColumna,  // , columna
        DespuesDeColumna // columna,
    }
}
