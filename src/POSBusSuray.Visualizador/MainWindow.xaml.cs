using System.Windows;
using POSBusSuray.Visualizador.Config;
using POSBusSuray.Visualizador.Services;
using POSBusSuray.Visualizador.ViewModels;
using Serilog;

namespace POSBusSuray.Visualizador
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly ILogger _logger;

        public MainWindow()
        {
            InitializeComponent();

            _logger = Log.ForContext<MainWindow>();
            _logger.Information("Inicializando MainWindow");

            try
            {
                // Obtener configuración
                var config = AppConfig.Configuration;

                // Crear servicios
                var databaseService = new DatabaseService(config.DatabaseConnection);
                var exportService = new ExportService(config.Export);

                // Crear y asignar el MainViewModel
                var mainViewModel = new MainViewModel(databaseService, exportService);
                DataContext = mainViewModel;

                _logger.Information("MainWindow inicializado correctamente");
            }
            catch (System.Exception ex)
            {
                _logger.Error(ex, "Error al inicializar MainWindow");
                MessageBox.Show(
                    $"Error al inicializar la ventana principal:\n{ex.Message}",
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
