using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using LiveCharts;
using LiveCharts.Wpf;
using POSBusSuray.Visualizador.Helpers;
using POSBusSuray.Visualizador.Models;
using POSBusSuray.Visualizador.Services;
using Serilog;

namespace POSBusSuray.Visualizador.ViewModels
{
    /// <summary>
    /// ViewModel para el Dashboard principal
    /// </summary>
    public class DashboardViewModel : BaseViewModel
    {
        private readonly ILogger _logger;
        private readonly IDataService _dataService;

        // Estadísticas del día
        private decimal _totalIngresosDia;
        public decimal TotalIngresosDia
        {
            get => _totalIngresosDia;
            set => SetProperty(ref _totalIngresosDia, value);
        }

        private int _numeroCierresDia;
        public int NumeroCierresDia
        {
            get => _numeroCierresDia;
            set => SetProperty(ref _numeroCierresDia, value);
        }

        private int _totalTransaccionesDia;
        public int TotalTransaccionesDia
        {
            get => _totalTransaccionesDia;
            set => SetProperty(ref _totalTransaccionesDia, value);
        }

        private decimal _promedioTransaccion;
        public decimal PromedioTransaccion
        {
            get => _promedioTransaccion;
            set => SetProperty(ref _promedioTransaccion, value);
        }

        // Estado de conexión
        private bool _conexionActiva;
        public bool ConexionActiva
        {
            get => _conexionActiva;
            set => SetProperty(ref _conexionActiva, value);
        }

        private DateTime? _ultimaSincronizacion;
        public DateTime? UltimaSincronizacion
        {
            get => _ultimaSincronizacion;
            set => SetProperty(ref _ultimaSincronizacion, value);
        }

        // Propiedades formateadas para la UI
        public string TotalIngresosDiaFormateado => CurrencyHelper.FormatearPesosChilenos(TotalIngresosDia);
        public string PromedioTransaccionFormateado => CurrencyHelper.FormatearPesosChilenos(PromedioTransaccion);
        public string UltimaSincronizacionTexto => UltimaSincronizacion.HasValue
            ? DateTimeHelper.ObtenerTextoRelativo(UltimaSincronizacion.Value)
            : "Sin sincronizar";

        // Gráficos
        public SeriesCollection IngresosPorDiaSeries { get; set; }
        public string[] IngresosPorDiaLabels { get; set; }

        public SeriesCollection DistribucionVentasSeries { get; set; }

        // Comandos
        public ICommand ActualizarDatosCommand { get; }

        /// <summary>
        /// Constructor del DashboardViewModel
        /// </summary>
        public DashboardViewModel(IDataService dataService)
        {
            _logger = Log.ForContext<DashboardViewModel>();
            _dataService = dataService;

            // Inicializar gráficos
            IngresosPorDiaSeries = new SeriesCollection();
            IngresosPorDiaLabels = Array.Empty<string>();
            DistribucionVentasSeries = new SeriesCollection();

            // Inicializar comandos
            ActualizarDatosCommand = new AsyncRelayCommand(CargarDatosAsync);

            _logger.Information("DashboardViewModel inicializado");
        }

        /// <summary>
        /// Carga los datos del dashboard
        /// </summary>
        public async Task CargarDatosAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            ClearMessages();

            try
            {
                _logger.Debug("Cargando datos del dashboard");

                // Verificar conexión
                ConexionActiva = await _dataService.ProbarConexionAsync();

                if (!ConexionActiva)
                {
                    ErrorMessage = "No se pudo conectar a la base de datos";
                    _logger.Warning("Conexión a base de datos fallida");
                    return;
                }

                // Obtener estadísticas del día actual
                var stats = await _dataService.ObtenerEstadisticasDiaAsync(DateTime.Today);

                TotalIngresosDia = stats.TotalIngresosDia;
                NumeroCierresDia = stats.NumeroCierresDia;
                TotalTransaccionesDia = stats.TotalTransaccionesDia;
                PromedioTransaccion = stats.PromedioTransaccion;
                UltimaSincronizacion = stats.UltimaSincronizacion;

                // Notificar cambios en propiedades calculadas
                OnPropertyChanged(nameof(TotalIngresosDiaFormateado));
                OnPropertyChanged(nameof(PromedioTransaccionFormateado));
                OnPropertyChanged(nameof(UltimaSincronizacionTexto));

                // Cargar datos de gráficos
                await CargarGraficoIngresosPorDiaAsync();

                StatusMessage = $"Datos actualizados - {DateTime.Now:HH:mm:ss}";
                _logger.Information("Datos del dashboard cargados exitosamente");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar datos: {ex.Message}";
                _logger.Error(ex, "Error al cargar datos del dashboard");
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Carga los datos del gráfico de ingresos por día
        /// </summary>
        private async Task CargarGraficoIngresosPorDiaAsync()
        {
            try
            {
                var datos = await _dataService.ObtenerIngresosPorDiaAsync(7);

                var valores = new ChartValues<decimal>();
                var labels = new string[datos.Count];

                for (int i = 0; i < datos.Count; i++)
                {
                    valores.Add(datos[i].Value);
                    labels[i] = datos[i].Label;
                }

                IngresosPorDiaSeries.Clear();
                IngresosPorDiaSeries.Add(new LineSeries
                {
                    Title = "Ingresos",
                    Values = valores,
                    PointGeometry = DefaultGeometries.Circle,
                    PointGeometrySize = 10
                });

                IngresosPorDiaLabels = labels;
                OnPropertyChanged(nameof(IngresosPorDiaLabels));

                _logger.Debug("Gráfico de ingresos por día cargado");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al cargar gráfico de ingresos por día");
            }
        }
    }
}
