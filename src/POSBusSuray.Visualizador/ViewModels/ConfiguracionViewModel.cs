using System;
using System.Threading.Tasks;
using System.Windows.Input;
using POSBusSuray.Visualizador.Config;
using POSBusSuray.Visualizador.Helpers;
using POSBusSuray.Visualizador.Models;
using POSBusSuray.Visualizador.Services;
using Serilog;

namespace POSBusSuray.Visualizador.ViewModels
{
    /// <summary>
    /// ViewModel para la configuración de la aplicación
    /// </summary>
    public class ConfiguracionViewModel : BaseViewModel
    {
        private readonly ILogger _logger;
        private readonly IDataService _dataService;

        // Configuración de base de datos
        private string _host = "api.danteaguerorodriguez.work";
        public string Host
        {
            get => _host;
            set => SetProperty(ref _host, value);
        }

        private int _port = 5432;
        public int Port
        {
            get => _port;
            set => SetProperty(ref _port, value);
        }

        private string _database = "posbus_suray";
        public string Database
        {
            get => _database;
            set => SetProperty(ref _database, value);
        }

        private string _username = "posbus_user";
        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        private string _password = string.Empty;
        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        // Configuración de aplicación
        private int _autoRefreshInterval = 300;
        public int AutoRefreshInterval
        {
            get => _autoRefreshInterval;
            set => SetProperty(ref _autoRefreshInterval, value);
        }

        private string _theme = "Light";
        public string Theme
        {
            get => _theme;
            set => SetProperty(ref _theme, value);
        }

        // Estado de conexión
        private bool _conexionExitosa;
        public bool ConexionExitosa
        {
            get => _conexionExitosa;
            set => SetProperty(ref _conexionExitosa, value);
        }

        private string _resultadoPrueba = string.Empty;
        public string ResultadoPrueba
        {
            get => _resultadoPrueba;
            set => SetProperty(ref _resultadoPrueba, value);
        }

        // Información de la aplicación
        public string VersionApp => AppConfig.ObtenerVersion();
        public string FechaHoraActual => DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        // Comandos
        public ICommand ProbarConexionCommand { get; }
        public ICommand GuardarConfiguracionCommand { get; }
        public ICommand CargarConfiguracionCommand { get; }

        /// <summary>
        /// Constructor del ConfiguracionViewModel
        /// </summary>
        public ConfiguracionViewModel(IDataService dataService)
        {
            _logger = Log.ForContext<ConfiguracionViewModel>();
            _dataService = dataService;

            // Inicializar comandos
            ProbarConexionCommand = new AsyncRelayCommand(ProbarConexionAsync);
            GuardarConfiguracionCommand = new AsyncRelayCommand(GuardarConfiguracionAsync);
            CargarConfiguracionCommand = new RelayCommand(CargarConfiguracion);

            // Cargar configuración actual
            CargarConfiguracion();

            _logger.Information("ConfiguracionViewModel inicializado");
        }

        /// <summary>
        /// Carga la configuración actual
        /// </summary>
        private void CargarConfiguracion()
        {
            try
            {
                var config = AppConfig.Configuration;

                Host = config.DatabaseConnection.Host;
                Port = config.DatabaseConnection.Port;
                Database = config.DatabaseConnection.Database;
                Username = config.DatabaseConnection.Username;
                Password = config.DatabaseConnection.Password;

                AutoRefreshInterval = config.AppSettings.AutoRefreshInterval;
                Theme = config.AppSettings.Theme;

                StatusMessage = "Configuración cargada";
                _logger.Information("Configuración cargada desde archivo");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar configuración: {ex.Message}";
                _logger.Error(ex, "Error al cargar configuración");
            }
        }

        /// <summary>
        /// Prueba la conexión a la base de datos con la configuración actual
        /// </summary>
        private async Task ProbarConexionAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            ClearMessages();
            ResultadoPrueba = string.Empty;

            try
            {
                _logger.Debug("Probando conexión a base de datos");

                // Crear configuración temporal para prueba
                var tempConfig = new DatabaseConfiguration
                {
                    Host = Host,
                    Port = Port,
                    Database = Database,
                    Username = Username,
                    Password = Password
                };

                // Crear servicio temporal
                var tempService = new DatabaseService(tempConfig);

                // Probar conexión
                ConexionExitosa = await tempService.ProbarConexionAsync();

                if (ConexionExitosa)
                {
                    ResultadoPrueba = "✓ Conexión exitosa";
                    StatusMessage = "Conexión establecida correctamente";
                    _logger.Information("Prueba de conexión exitosa");
                }
                else
                {
                    ResultadoPrueba = "✗ Error de conexión";
                    ErrorMessage = "No se pudo conectar a la base de datos. Verifique los datos.";
                    _logger.Warning("Prueba de conexión fallida");
                }
            }
            catch (Exception ex)
            {
                ConexionExitosa = false;
                ResultadoPrueba = "✗ Error";
                ErrorMessage = $"Error al probar conexión: {ex.Message}";
                _logger.Error(ex, "Error al probar conexión");
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Guarda la configuración actual
        /// </summary>
        private async Task GuardarConfiguracionAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            ClearMessages();

            try
            {
                _logger.Debug("Guardando configuración");

                // Validar datos
                if (string.IsNullOrWhiteSpace(Host) || string.IsNullOrWhiteSpace(Database) ||
                    string.IsNullOrWhiteSpace(Username))
                {
                    ErrorMessage = "Por favor complete todos los campos obligatorios";
                    return;
                }

                // Actualizar configuración de base de datos
                var dbConfig = new DatabaseConfiguration
                {
                    Host = Host,
                    Port = Port,
                    Database = Database,
                    Username = Username,
                    Password = Password
                };

                AppConfig.ActualizarConfiguracionBaseDatos(dbConfig);

                // Actualizar configuración de aplicación
                var appSettings = new AppSettings
                {
                    AutoRefreshInterval = AutoRefreshInterval,
                    Theme = Theme
                };

                AppConfig.ActualizarConfiguracionApp(appSettings);

                // Probar conexión con nueva configuración
                await ProbarConexionAsync();

                StatusMessage = "Configuración guardada exitosamente";
                _logger.Information("Configuración guardada");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al guardar configuración: {ex.Message}";
                _logger.Error(ex, "Error al guardar configuración");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
