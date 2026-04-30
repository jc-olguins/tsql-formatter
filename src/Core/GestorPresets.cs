using System.Collections.Generic;

namespace TSqlFormatter.Core
{
    /// <summary>
    /// Administra los presets de formato.
    /// </summary>
    public class GestorPresets
    {
        private readonly Dictionary<string, ConfiguracionFormateador> _presets = new();

        public GestorPresets()
        {
            InicializarPresetsIntegrados();
        }

        /// <summary>
        /// Obtiene todos los nombres de presets disponibles.
        /// </summary>
        public IEnumerable<string> NombresPreset => _presets.Keys;

        /// <summary>
        /// Obtiene un preset por nombre.
        /// </summary>
        /// <param name="nombre">El nombre del preset.</param>
        /// <returns>La configuración del preset, o nulo si no se encuentra.</returns>
        public ConfiguracionFormateador? ObtenerPreset(string nombre)
        {
            return _presets.TryGetValue(nombre, out var configuracion) ? configuracion : null;
        }

        /// <summary>
        /// Agrega o actualiza un preset personalizado.
        /// </summary>
        /// <param name="nombre">El nombre del preset.</param>
        /// <param name="configuracion">La configuración del preset.</param>
        public void GuardarPreset(string nombre, ConfiguracionFormateador configuracion)
        {
            _presets[nombre] = configuracion;
        }

        /// <summary>
        /// Elimina un preset.
        /// </summary>
        /// <param name="nombre">El nombre del preset.</param>
        /// <returns>Verdadero si se eliminó, falso si no se encontró.</returns>
        public bool EliminarPreset(string nombre)
        {
            return _presets.Remove(nombre);
        }

        private void InicializarPresetsIntegrados()
        {
            // Preset predeterminado (según la especificación)
            _presets["Predeterminado"] = new ConfiguracionFormateador
            {
                UsarTabulacion = true,
                TamanoSangria = 4,
                FormatoPalabrasClave = FormatoPalabrasClave.Mayusculas,
                PosicionComa = PosicionComa.AntesDeColumna,
                EspacioAlrededorOperadores = true,
                ForzarPalabraAs = true,
                NuevaLineaPorClausula = true,
                JoinEnLineaSeparada = true
            };

            // Preset compacto
            _presets["Compacto"] = new ConfiguracionFormateador
            {
                UsarTabulacion = false,
                TamanoSangria = 2,
                FormatoPalabrasClave = FormatoPalabrasClave.Mayusculas,
                PosicionComa = PosicionComa.DespuesDeColumna,
                EspacioAlrededorOperadores = true,
                ForzarPalabraAs = false,
                NuevaLineaPorClausula = true,
                JoinEnLineaSeparada = false
            };
        }
    }
}
