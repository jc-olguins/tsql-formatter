using System;
using System.Windows.Input;

namespace TSqlFormatter.Extension.ViewModels
{
    /// <summary>
    /// Implementación de comando que delega su funcionalidad a delegados.
    /// </summary>
    public class ComandoRelay : ICommand
    {
        private readonly Action<object?> _ejecutar;
        private readonly Func<object?, bool>? _puedeEjecutar;

        public ComandoRelay(Action<object?> ejecutar, Func<object?, bool>? puedeEjecutar = null)
        {
            _ejecutar = ejecutar ?? throw new ArgumentNullException(nameof(ejecutar));
            _puedeEjecutar = puedeEjecutar;
        }

        public ComandoRelay(Action ejecutar, Func<bool>? puedeEjecutar = null)
            : this(_ => ejecutar(), puedeEjecutar != null ? _ => puedeEjecutar() : null)
        {
        }

        public event EventHandler? CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public bool CanExecute(object? parameter)
        {
            return _puedeEjecutar?.Invoke(parameter) ?? true;
        }

        public void Execute(object? parameter)
        {
            _ejecutar(parameter);
        }

        public void NotificarCambiosPuedeEjecutar()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
