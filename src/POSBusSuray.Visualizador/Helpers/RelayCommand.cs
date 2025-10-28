using System;
using System.Windows.Input;

namespace POSBusSuray.Visualizador.Helpers
{
    /// <summary>
    /// Implementación de ICommand para MVVM
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action<object?> _execute;
        private readonly Func<object?, bool>? _canExecute;

        /// <summary>
        /// Evento que se dispara cuando cambia la capacidad de ejecutar el comando
        /// </summary>
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        /// <summary>
        /// Constructor para comando sin parámetros
        /// </summary>
        /// <param name="execute">Acción a ejecutar</param>
        public RelayCommand(Action execute)
            : this(execute, null)
        {
        }

        /// <summary>
        /// Constructor para comando sin parámetros con validación
        /// </summary>
        /// <param name="execute">Acción a ejecutar</param>
        /// <param name="canExecute">Función que determina si se puede ejecutar</param>
        public RelayCommand(Action execute, Func<bool>? canExecute)
        {
            _execute = _ => execute();
            _canExecute = canExecute != null ? _ => canExecute() : null;
        }

        /// <summary>
        /// Constructor para comando con parámetros
        /// </summary>
        /// <param name="execute">Acción a ejecutar con parámetro</param>
        /// <param name="canExecute">Función que determina si se puede ejecutar</param>
        public RelayCommand(Action<object?> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Determina si el comando puede ejecutarse
        /// </summary>
        /// <param name="parameter">Parámetro del comando</param>
        /// <returns>True si se puede ejecutar, False en caso contrario</returns>
        public bool CanExecute(object? parameter)
        {
            return _canExecute == null || _canExecute(parameter);
        }

        /// <summary>
        /// Ejecuta el comando
        /// </summary>
        /// <param name="parameter">Parámetro del comando</param>
        public void Execute(object? parameter)
        {
            _execute(parameter);
        }

        /// <summary>
        /// Notifica que el estado de CanExecute ha cambiado
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }

    /// <summary>
    /// Comando asíncrono para operaciones que requieren await
    /// </summary>
    public class AsyncRelayCommand : ICommand
    {
        private readonly Func<object?, Task> _execute;
        private readonly Func<object?, bool>? _canExecute;
        private bool _isExecuting;

        /// <summary>
        /// Evento que se dispara cuando cambia la capacidad de ejecutar el comando
        /// </summary>
        public event EventHandler? CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        /// <summary>
        /// Constructor para comando asíncrono sin parámetros
        /// </summary>
        /// <param name="execute">Función asíncrona a ejecutar</param>
        public AsyncRelayCommand(Func<Task> execute)
            : this(execute, null)
        {
        }

        /// <summary>
        /// Constructor para comando asíncrono sin parámetros con validación
        /// </summary>
        /// <param name="execute">Función asíncrona a ejecutar</param>
        /// <param name="canExecute">Función que determina si se puede ejecutar</param>
        public AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute)
        {
            _execute = _ => execute();
            _canExecute = canExecute != null ? _ => canExecute() : null;
        }

        /// <summary>
        /// Constructor para comando asíncrono con parámetros
        /// </summary>
        /// <param name="execute">Función asíncrona a ejecutar con parámetro</param>
        /// <param name="canExecute">Función que determina si se puede ejecutar</param>
        public AsyncRelayCommand(Func<object?, Task> execute, Func<object?, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Determina si el comando puede ejecutarse
        /// </summary>
        public bool CanExecute(object? parameter)
        {
            return !_isExecuting && (_canExecute == null || _canExecute(parameter));
        }

        /// <summary>
        /// Ejecuta el comando de forma asíncrona
        /// </summary>
        public async void Execute(object? parameter)
        {
            if (_isExecuting)
                return;

            _isExecuting = true;
            RaiseCanExecuteChanged();

            try
            {
                await _execute(parameter);
            }
            finally
            {
                _isExecuting = false;
                RaiseCanExecuteChanged();
            }
        }

        /// <summary>
        /// Notifica que el estado de CanExecute ha cambiado
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
