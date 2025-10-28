using System;
using System.Windows.Input;
using POSBusSuray.Visualizador.Helpers;
using POSBusSuray.Visualizador.Services;
using Serilog;

namespace POSBusSuray.Visualizador.ViewModels
{
    /// <summary>
    /// ViewModel principal de la aplicación que maneja la navegación
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        private readonly ILogger _logger;
        private readonly IDataService _dataService;

        private BaseViewModel? _currentViewModel;
        /// <summary>
        /// ViewModel actual mostrado en el área de contenido
        /// </summary>
        public BaseViewModel? CurrentViewModel
        {
            get => _currentViewModel;
            set => SetProperty(ref _currentViewModel, value);
        }

        private string _currentViewName = "Dashboard";
        /// <summary>
        /// Nombre de la vista actual
        /// </summary>
        public string CurrentViewName
        {
            get => _currentViewName;
            set => SetProperty(ref _currentViewName, value);
        }

        // ViewModels de las diferentes secciones
        public DashboardViewModel DashboardViewModel { get; }
        public CierresViewModel CierresViewModel { get; }
        public EstadisticasViewModel EstadisticasViewModel { get; }
        public ConfiguracionViewModel ConfiguracionViewModel { get; }

        // Comandos de navegación
        public ICommand NavigateToDashboardCommand { get; }
        public ICommand NavigateToCierresCommand { get; }
        public ICommand NavigateToEstadisticasCommand { get; }
        public ICommand NavigateToConfiguracionCommand { get; }

        /// <summary>
        /// Constructor del MainViewModel
        /// </summary>
        public MainViewModel(IDataService dataService, ExportService exportService)
        {
            _logger = Log.ForContext<MainViewModel>();
            _dataService = dataService;

            // Inicializar ViewModels
            DashboardViewModel = new DashboardViewModel(dataService);
            CierresViewModel = new CierresViewModel(dataService, exportService);
            EstadisticasViewModel = new EstadisticasViewModel(dataService);
            ConfiguracionViewModel = new ConfiguracionViewModel(dataService);

            // Inicializar comandos
            NavigateToDashboardCommand = new RelayCommand(NavigateToDashboard);
            NavigateToCierresCommand = new RelayCommand(NavigateToCierres);
            NavigateToEstadisticasCommand = new RelayCommand(NavigateToEstadisticas);
            NavigateToConfiguracionCommand = new RelayCommand(NavigateToConfiguracion);

            // Mostrar dashboard por defecto
            NavigateToDashboard();

            _logger.Information("MainViewModel inicializado");
        }

        /// <summary>
        /// Navega al Dashboard
        /// </summary>
        private void NavigateToDashboard()
        {
            CurrentViewModel = DashboardViewModel;
            CurrentViewName = "Dashboard";
            DashboardViewModel.CargarDatosAsync();
            _logger.Debug("Navegado a Dashboard");
        }

        /// <summary>
        /// Navega a la vista de Cierres
        /// </summary>
        private void NavigateToCierres()
        {
            CurrentViewModel = CierresViewModel;
            CurrentViewName = "Cierres de Caja";
            CierresViewModel.CargarCierresAsync();
            _logger.Debug("Navegado a Cierres");
        }

        /// <summary>
        /// Navega a la vista de Estadísticas
        /// </summary>
        private void NavigateToEstadisticas()
        {
            CurrentViewModel = EstadisticasViewModel;
            CurrentViewName = "Estadísticas";
            EstadisticasViewModel.CargarEstadisticasAsync();
            _logger.Debug("Navegado a Estadísticas");
        }

        /// <summary>
        /// Navega a la vista de Configuración
        /// </summary>
        private void NavigateToConfiguracion()
        {
            CurrentViewModel = ConfiguracionViewModel;
            CurrentViewName = "Configuración";
            _logger.Debug("Navegado a Configuración");
        }
    }
}
