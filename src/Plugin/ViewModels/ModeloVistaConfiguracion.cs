using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using TSqlFormatter.Core;

namespace TSqlFormatter.Extension.ViewModels
{
    /// <summary>
    /// ViewModel para la ventana de configuración.
    /// </summary>
    public class ModeloVistaConfiguracion : ModeloVistaBase
    {
        private readonly GestorConfiguracion _gestorConfiguracion;
        private readonly GestorPresets _gestorPresets;
        private readonly Formateador _formateador;

        private ConfiguracionFormateador _configuracion;
        private string _presetSeleccionado = "Predeterminado";
        private string _entradaPrevia = "select id, name, email from users u inner join orders o on u.id = o.user_id where u.status = 'active' and o.amount > 100";
        private string _salidaPrevia = "";
        private string _teclaAtajo = "";
        private bool _aplicarASeleccion = false;

        public ModeloVistaConfiguracion()
        {
            _gestorConfiguracion = new GestorConfiguracion();
            _gestorPresets = new GestorPresets();
            _configuracion = _gestorConfiguracion.CargarConfiguracion();
            _formateador = new Formateador(_configuracion);

            // Inicializar comandos
            ComandoGuardar = new ComandoRelay(Guardar);
            ComandoCancelar = new ComandoRelay(Cancelar);
            ComandoRestablecerPredeterminado = new ComandoRelay(RestablecerPredeterminado);
            ComandoAplicarPreset = new ComandoRelay(AplicarPreset);

            // Inicializar presets
            ListaPresets = new ObservableCollection<string>(_gestorPresets.NombresPreset);

            // Actualizar vista previa
            ActualizarVistaPrevia();
        }

        #region Propiedades

        /// <summary>
        /// Obtiene o establece si se usan tabulaciones para la sangría.
        /// </summary>
        public bool UsarTabulacion
        {
            get => _configuracion.UsarTabulacion;
            set
            {
                if (_configuracion.UsarTabulacion != value)
                {
                    _configuracion.UsarTabulacion = value;
                    AlCambiarPropiedad();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece el tamaño de sangría (espacios).
        /// </summary>
        public int TamanoSangria
        {
            get => _configuracion.TamanoSangria;
            set
            {
                if (_configuracion.TamanoSangria != value)
                {
                    _configuracion.TamanoSangria = value;
                    AlCambiarPropiedad();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece la opción de formato de palabras clave.
        /// </summary>
        public FormatoPalabrasClave FormatoPalabrasClave
        {
            get => _configuracion.FormatoPalabrasClave;
            set
            {
                if (_configuracion.FormatoPalabrasClave != value)
                {
                    _configuracion.FormatoPalabrasClave = value;
                    AlCambiarPropiedad();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece la opción de posición de la coma.
        /// </summary>
        public PosicionComa PosicionComa
        {
            get => _configuracion.PosicionComa;
            set
            {
                if (_configuracion.PosicionComa != value)
                {
                    _configuracion.PosicionComa = value;
                    AlCambiarPropiedad();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece si se añaden espacios alrededor de los operadores.
        /// </summary>
        public bool EspacioAlrededorOperadores
        {
            get => _configuracion.EspacioAlrededorOperadores;
            set
            {
                if (_configuracion.EspacioAlrededorOperadores != value)
                {
                    _configuracion.EspacioAlrededorOperadores = value;
                    AlCambiarPropiedad();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece si se fuerza la palabra clave AS para los alias.
        /// </summary>
        public bool ForzarPalabraAs
        {
            get => _configuracion.ForzarPalabraAs;
            set
            {
                if (_configuracion.ForzarPalabraAs != value)
                {
                    _configuracion.ForzarPalabraAs = value;
                    AlCambiarPropiedad();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece si se coloca cada cláusula en una nueva línea.
        /// </summary>
        public bool NuevaLineaPorClausula
        {
            get => _configuracion.NuevaLineaPorClausula;
            set
            {
                if (_configuracion.NuevaLineaPorClausula != value)
                {
                    _configuracion.NuevaLineaPorClausula = value;
                    AlCambiarPropiedad();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece si los JOIN se colocan en líneas separadas.
        /// </summary>
        public bool JoinEnLineaSeparada
        {
            get => _configuracion.JoinEnLineaSeparada;
            set
            {
                if (_configuracion.JoinEnLineaSeparada != value)
                {
                    _configuracion.JoinEnLineaSeparada = value;
                    AlCambiarPropiedad();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece el nombre del preset seleccionado.
        /// </summary>
        public string PresetSeleccionado
        {
            get => _presetSeleccionado;
            set => EstablecerPropiedad(ref _presetSeleccionado, value);
        }

        /// <summary>
        /// Obtiene los presets disponibles.
        /// </summary>
        public ObservableCollection<string> ListaPresets { get; }

        /// <summary>
        /// Obtiene o establece la tecla de atajo.
        /// </summary>
        public string TeclaAtajo
        {
            get => _teclaAtajo;
            set => EstablecerPropiedad(ref _teclaAtajo, value);
        }

        /// <summary>
        /// Obtiene o establece si se aplica el formato solo a la selección.
        /// </summary>
        public bool AplicarASeleccion
        {
            get => _aplicarASeleccion;
            set => EstablecerPropiedad(ref _aplicarASeleccion, value);
        }

        /// <summary>
        /// Obtiene o establece el SQL de entrada de la vista previa.
        /// </summary>
        public string EntradaPrevia
        {
            get => _entradaPrevia;
            set
            {
                if (EstablecerPropiedad(ref _entradaPrevia, value))
                {
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene el SQL de salida de la vista previa.
        /// </summary>
        public string SalidaPrevia
        {
            get => _salidaPrevia;
            private set => EstablecerPropiedad(ref _salidaPrevia, value);
        }

        #endregion

        #region Comandos

        public ICommand ComandoGuardar { get; }
        public ICommand ComandoCancelar { get; }
        public ICommand ComandoRestablecerPredeterminado { get; }
        public ICommand ComandoAplicarPreset { get; }

        #endregion

        #region Eventos

        public event EventHandler? SolicitarCierre;

        #endregion

        #region Métodos

        private void Guardar()
        {
            _gestorConfiguracion.GuardarConfigPersonal(_configuracion);
            SolicitarCierre?.Invoke(this, EventArgs.Empty);
        }

        private void Cancelar()
        {
            SolicitarCierre?.Invoke(this, EventArgs.Empty);
        }

        private void RestablecerPredeterminado()
        {
            _configuracion = ConfiguracionFormateador.Predeterminado;
            ActualizarTodasLasPropiedades();
            ActualizarVistaPrevia();
        }

        private void AplicarPreset()
        {
            var preset = _gestorPresets.ObtenerPreset(PresetSeleccionado);
            if (preset != null)
            {
                _configuracion = new ConfiguracionFormateador
                {
                    UsarTabulacion = preset.UsarTabulacion,
                    TamanoSangria = preset.TamanoSangria,
                    FormatoPalabrasClave = preset.FormatoPalabrasClave,
                    PosicionComa = preset.PosicionComa,
                    EspacioAlrededorOperadores = preset.EspacioAlrededorOperadores,
                    ForzarPalabraAs = preset.ForzarPalabraAs,
                    NuevaLineaPorClausula = preset.NuevaLineaPorClausula,
                    JoinEnLineaSeparada = preset.JoinEnLineaSeparada
                };
                ActualizarTodasLasPropiedades();
                ActualizarVistaPrevia();
            }
        }

        private void ActualizarVistaPrevia()
        {
            try
            {
                var formateador = new Formateador(_configuracion);
                SalidaPrevia = formateador.Formatear(_entradaPrevia) ?? string.Empty;
            }
            catch (Exception ex)
            {
                SalidaPrevia = $"Error: {ex.Message}";
            }
        }

        private void ActualizarTodasLasPropiedades()
        {
            AlCambiarPropiedad(nameof(UsarTabulacion));
            AlCambiarPropiedad(nameof(TamanoSangria));
            AlCambiarPropiedad(nameof(FormatoPalabrasClave));
            AlCambiarPropiedad(nameof(PosicionComa));
            AlCambiarPropiedad(nameof(EspacioAlrededorOperadores));
            AlCambiarPropiedad(nameof(ForzarPalabraAs));
            AlCambiarPropiedad(nameof(NuevaLineaPorClausula));
            AlCambiarPropiedad(nameof(JoinEnLineaSeparada));
        }

        /// <summary>
        /// Obtiene la configuración actual.
        /// </summary>
        public ConfiguracionFormateador ObtenerConfiguracion() => _configuracion;

        #endregion
    }
}
        private readonly GestorConfiguracion _gestorConfiguracion;
        private readonly GestorPresets _gestorPresets;
        private readonly Formateador _formateador;

        private ConfiguracionFormateador _configuracion;
        private string _presetSeleccionado = "Predeterminado";
        private string _entradaVistaPreviaStr = "select id, name, email from users u inner join orders o on u.id = o.user_id where u.status = 'active' and o.amount > 100";
        private string _salidaVistaPrevia = "";
        private string _teclaAtajo = "";
        private bool _aplicarASeleccion = false;

        public ModeloVistaConfiguracion()
        {
            _gestorConfiguracion = new GestorConfiguracion();
            _gestorPresets = new GestorPresets();
            _configuracion = _gestorConfiguracion.CargarConfiguracion();
            _formateador = new Formateador(_configuracion);

            // Inicializar comandos
            ComandoGuardar = new ComandoRelay(Guardar);
            ComandoCancelar = new ComandoRelay(Cancelar);
            ComandoRestablecerPredeterminado = new ComandoRelay(RestablecerPredeterminado);
            ComandoAplicarPreset = new ComandoRelay(AplicarPreset);

            // Inicializar presets
            Presets = new ObservableCollection<string>(_gestorPresets.NombresPreset);

            // Actualizar vista previa
            ActualizarVistaPrevia();
        }

        #region Propiedades

        /// <summary>
        /// Obtiene o establece si se usan tabulaciones para la sangría.
        /// </summary>
        public bool UsarTabulacion
        {
            get => _configuracion.UsarTabulacion;
            set
            {
                if (_configuracion.UsarTabulacion != value)
                {
                    _configuracion.UsarTabulacion = value;
                    OnPropertyChanged();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece el tamaño de sangría (espacios).
        /// </summary>
        public int TamanoSangria
        {
            get => _configuracion.TamanoSangria;
            set
            {
                if (_configuracion.TamanoSangria != value)
                {
                    _configuracion.TamanoSangria = value;
                    OnPropertyChanged();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece la opción de formato de palabras clave.
        /// </summary>
        public FormatoPalabrasClave FormatoPalabrasClave
        {
            get => _configuracion.FormatoPalabrasClave;
            set
            {
                if (_configuracion.FormatoPalabrasClave != value)
                {
                    _configuracion.FormatoPalabrasClave = value;
                    OnPropertyChanged();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece la opción de posición de la coma.
        /// </summary>
        public PosicionComa PosicionComa
        {
            get => _configuracion.PosicionComa;
            set
            {
                if (_configuracion.PosicionComa != value)
                {
                    _configuracion.PosicionComa = value;
                    OnPropertyChanged();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece si se añaden espacios alrededor de los operadores.
        /// </summary>
        public bool EspacioAlrededorOperadores
        {
            get => _configuracion.EspacioAlrededorOperadores;
            set
            {
                if (_configuracion.EspacioAlrededorOperadores != value)
                {
                    _configuracion.EspacioAlrededorOperadores = value;
                    OnPropertyChanged();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece si se fuerza la palabra clave AS para los alias.
        /// </summary>
        public bool ForzarPalabraAs
        {
            get => _configuracion.ForzarPalabraAs;
            set
            {
                if (_configuracion.ForzarPalabraAs != value)
                {
                    _configuracion.ForzarPalabraAs = value;
                    OnPropertyChanged();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece si se coloca cada cláusula en una nueva línea.
        /// </summary>
        public bool NuevaLineaPorClausula
        {
            get => _configuracion.NuevaLineaPorClausula;
            set
            {
                if (_configuracion.NuevaLineaPorClausula != value)
                {
                    _configuracion.NuevaLineaPorClausula = value;
                    OnPropertyChanged();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece si los JOIN se colocan en líneas separadas.
        /// </summary>
        public bool JoinEnLineaSeparada
        {
            get => _configuracion.JoinEnLineaSeparada;
            set
            {
                if (_configuracion.JoinEnLineaSeparada != value)
                {
                    _configuracion.JoinEnLineaSeparada = value;
                    OnPropertyChanged();
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene o establece el nombre del preset seleccionado.
        /// </summary>
        public string PresetSeleccionado
        {
            get => _presetSeleccionado;
            set => SetProperty(ref _presetSeleccionado, value);
        }

        /// <summary>
        /// Obtiene los presets disponibles.
        /// </summary>
        public ObservableCollection<string> Presets { get; }

        /// <summary>
        /// Obtiene o establece la tecla de atajo.
        /// </summary>
        public string TeclaAtajo
        {
            get => _teclaAtajo;
            set => SetProperty(ref _teclaAtajo, value);
        }

        /// <summary>
        /// Obtiene o establece si se aplica el formato solo a la selección.
        /// </summary>
        public bool AplicarASeleccion
        {
            get => _aplicarASeleccion;
            set => SetProperty(ref _aplicarASeleccion, value);
        }

        /// <summary>
        /// Obtiene o establece el SQL de entrada de la vista previa.
        /// </summary>
        public string EntradaVistaPrevia
        {
            get => _entradaVistaPreviaStr;
            set
            {
                if (SetProperty(ref _entradaVistaPreviaStr, value))
                {
                    ActualizarVistaPrevia();
                }
            }
        }

        /// <summary>
        /// Obtiene el SQL de salida de la vista previa.
        /// </summary>
        public string SalidaVistaPrevia
        {
            get => _salidaVistaPrevia;
            private set => SetProperty(ref _salidaVistaPrevia, value);
        }

        #endregion

        #region Comandos

        public ICommand ComandoGuardar { get; }
        public ICommand ComandoCancelar { get; }
        public ICommand ComandoRestablecerPredeterminado { get; }
        public ICommand ComandoAplicarPreset { get; }

        #endregion

        #region Eventos

        public event EventHandler? SolicitarCierre;

        #endregion

        #region Métodos

        private void Guardar()
        {
            _gestorConfiguracion.GuardarConfigPersonal(_configuracion);
            SolicitarCierre?.Invoke(this, EventArgs.Empty);
        }

        private void Cancelar()
        {
            SolicitarCierre?.Invoke(this, EventArgs.Empty);
        }

        private void RestablecerPredeterminado()
        {
            _configuracion = ConfiguracionFormateador.Predeterminado;
            ActualizarTodasLasPropiedades();
            ActualizarVistaPrevia();
        }

        private void AplicarPreset()
        {
            var preset = _gestorPresets.ObtenerPreset(PresetSeleccionado);
            if (preset != null)
            {
                _configuracion = new ConfiguracionFormateador
                {
                    UsarTabulacion = preset.UsarTabulacion,
                    TamanoSangria = preset.TamanoSangria,
                    FormatoPalabrasClave = preset.FormatoPalabrasClave,
                    PosicionComa = preset.PosicionComa,
                    EspacioAlrededorOperadores = preset.EspacioAlrededorOperadores,
                    ForzarPalabraAs = preset.ForzarPalabraAs,
                    NuevaLineaPorClausula = preset.NuevaLineaPorClausula,
                    JoinEnLineaSeparada = preset.JoinEnLineaSeparada
                };
                ActualizarTodasLasPropiedades();
                ActualizarVistaPrevia();
            }
        }

        private void ActualizarVistaPrevia()
        {
            try
            {
                var formateador = new Formateador(_configuracion);
                SalidaVistaPrevia = formateador.Formatear(_entradaVistaPreviaStr) ?? string.Empty;
            }
            catch (Exception ex)
            {
                SalidaVistaPrevia = $"Error: {ex.Message}";
            }
        }

        private void ActualizarTodasLasPropiedades()
        {
            OnPropertyChanged(nameof(UsarTabulacion));
            OnPropertyChanged(nameof(TamanoSangria));
            OnPropertyChanged(nameof(FormatoPalabrasClave));
            OnPropertyChanged(nameof(PosicionComa));
            OnPropertyChanged(nameof(EspacioAlrededorOperadores));
            OnPropertyChanged(nameof(ForzarPalabraAs));
            OnPropertyChanged(nameof(NuevaLineaPorClausula));
            OnPropertyChanged(nameof(JoinEnLineaSeparada));
        }

        /// <summary>
        /// Obtiene la configuración actual.
        /// </summary>
        public ConfiguracionFormateador ObtenerConfiguracion() => _configuracion;

        #endregion
    }
}

