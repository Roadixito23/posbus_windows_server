using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace POSBusSuray.Visualizador.ViewModels
{
    /// <summary>
    /// Clase base para todos los ViewModels con implementación de INotifyPropertyChanged
    /// </summary>
    public class BaseViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// Evento que se dispara cuando cambia una propiedad
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>
        /// Notifica que una propiedad ha cambiado
        /// </summary>
        /// <param name="propertyName">Nombre de la propiedad que cambió</param>
        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Establece el valor de una propiedad y notifica el cambio si es diferente
        /// </summary>
        /// <typeparam name="T">Tipo de la propiedad</typeparam>
        /// <param name="storage">Campo de respaldo</param>
        /// <param name="value">Nuevo valor</param>
        /// <param name="propertyName">Nombre de la propiedad</param>
        /// <returns>True si el valor cambió, False en caso contrario</returns>
        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
        {
            if (Equals(storage, value))
            {
                return false;
            }

            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        private bool _isBusy;
        /// <summary>
        /// Indica si el ViewModel está realizando una operación
        /// </summary>
        public bool IsBusy
        {
            get => _isBusy;
            set => SetProperty(ref _isBusy, value);
        }

        private string _statusMessage = string.Empty;
        /// <summary>
        /// Mensaje de estado actual
        /// </summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        private string _errorMessage = string.Empty;
        /// <summary>
        /// Mensaje de error actual
        /// </summary>
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        /// <summary>
        /// Limpia los mensajes de estado y error
        /// </summary>
        protected void ClearMessages()
        {
            StatusMessage = string.Empty;
            ErrorMessage = string.Empty;
        }
    }
}
