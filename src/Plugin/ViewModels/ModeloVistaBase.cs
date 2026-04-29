using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace TSqlFormatter.Extension.ViewModels
{
    /// <summary>
    /// Clase base para ViewModels que implementan INotifyPropertyChanged.
    /// </summary>
    public abstract class ModeloVistaBase : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void AlCambiarPropiedad([CallerMemberName] string? nombrePropiedad = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombrePropiedad));
        }

        protected bool EstablecerPropiedad<T>(ref T campo, T valor, [CallerMemberName] string? nombrePropiedad = null)
        {
            if (Equals(campo, valor)) return false;
            campo = valor;
            AlCambiarPropiedad(nombrePropiedad);
            return true;
        }
    }
}
