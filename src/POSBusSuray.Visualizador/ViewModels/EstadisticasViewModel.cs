using System;
using System.Threading.Tasks;
using System.Windows.Input;
using LiveCharts;
using LiveCharts.Wpf;
using POSBusSuray.Visualizador.Helpers;
using POSBusSuray.Visualizador.Services;
using Serilog;

namespace POSBusSuray.Visualizador.ViewModels
{
    /// <summary>
    /// ViewModel para la vista de estadísticas
    /// </summary>
    public class EstadisticasViewModel : BaseViewModel
    {
        private readonly ILogger _logger;
        private readonly IDataService _dataService;

        // Período seleccionado
        private string _periodoSeleccionado = "Esta Semana";
        public string PeriodoSeleccionado
        {
            get => _periodoSeleccionado;
            set
            {
                if (SetProperty(ref _periodoSeleccionado, value))
                {
                    ActualizarFechasPorPeriodo();
                    CargarEstadisticasAsync();
                }
            }
        }

        private DateTime _fechaInicio;
        public DateTime FechaInicio
        {
            get => _fechaInicio;
            set => SetProperty(ref _fechaInicio, value);
        }

        private DateTime _fechaFin;
        public DateTime FechaFin
        {
            get => _fechaFin;
            set => SetProperty(ref _fechaFin, value);
        }

        // Estadísticas del período
        private decimal _totalIngresos;
        public decimal TotalIngresos
        {
            get => _totalIngresos;
            set => SetProperty(ref _totalIngresos, value);
        }

        private int _totalTransacciones;
        public int TotalTransacciones
        {
            get => _totalTransacciones;
            set => SetProperty(ref _totalTransacciones, value);
        }

        private decimal _promedioPorDia;
        public decimal PromedioPorDia
        {
            get => _promedioPorDia;
            set => SetProperty(ref _promedioPorDia, value);
        }

        // Propiedades formateadas
        public string TotalIngresosFormateado => CurrencyHelper.FormatearPesosChilenos(TotalIngresos);
        public string PromedioPorDiaFormateado => CurrencyHelper.FormatearPesosChilenos(PromedioPorDia);

        // Gráficos
        public SeriesCollection EvolucionIngresosSeries { get; set; }
        public string[] EvolucionIngresosLabels { get; set; }

        // Comandos
        public ICommand ActualizarCommand { get; }
        public ICommand SeleccionarHoyCommand { get; }
        public ICommand SeleccionarSemanaCommand { get; }
        public ICommand SeleccionarMesCommand { get; }

        /// <summary>
        /// Constructor del EstadisticasViewModel
        /// </summary>
        public EstadisticasViewModel(IDataService dataService)
        {
            _logger = Log.ForContext<EstadisticasViewModel>();
            _dataService = dataService;

            // Inicializar gráficos
            EvolucionIngresosSeries = new SeriesCollection();
            EvolucionIngresosLabels = Array.Empty<string>();

            // Inicializar comandos
            ActualizarCommand = new AsyncRelayCommand(CargarEstadisticasAsync);
            SeleccionarHoyCommand = new RelayCommand(() => PeriodoSeleccionado = "Hoy");
            SeleccionarSemanaCommand = new RelayCommand(() => PeriodoSeleccionado = "Esta Semana");
            SeleccionarMesCommand = new RelayCommand(() => PeriodoSeleccionado = "Este Mes");

            // Configurar período inicial
            ActualizarFechasPorPeriodo();

            _logger.Information("EstadisticasViewModel inicializado");
        }

        /// <summary>
        /// Actualiza las fechas según el período seleccionado
        /// </summary>
        private void ActualizarFechasPorPeriodo()
        {
            switch (PeriodoSeleccionado)
            {
                case "Hoy":
                    FechaInicio = DateTime.Today;
                    FechaFin = DateTime.Today;
                    break;

                case "Esta Semana":
                    FechaInicio = DateTimeHelper.InicioSemana(DateTime.Today);
                    FechaFin = DateTimeHelper.FinSemana(DateTime.Today);
                    break;

                case "Este Mes":
                    FechaInicio = DateTimeHelper.InicioMes(DateTime.Today);
                    FechaFin = DateTimeHelper.FinMes(DateTime.Today);
                    break;

                default:
                    FechaInicio = DateTime.Today.AddDays(-30);
                    FechaFin = DateTime.Today;
                    break;
            }

            _logger.Debug($"Período actualizado: {PeriodoSeleccionado} ({FechaInicio:dd/MM/yyyy} - {FechaFin:dd/MM/yyyy})");
        }

        /// <summary>
        /// Carga las estadísticas del período seleccionado
        /// </summary>
        public async Task CargarEstadisticasAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            ClearMessages();

            try
            {
                _logger.Debug($"Cargando estadísticas para {PeriodoSeleccionado}");

                // Obtener totales del período
                TotalIngresos = await _dataService.ObtenerTotalIngresosAsync(FechaInicio, FechaFin);
                TotalTransacciones = await _dataService.ObtenerTotalTransaccionesAsync(FechaInicio, FechaFin);

                // Calcular promedio por día
                int dias = DateTimeHelper.DiferenciaEnDias(FechaInicio, FechaFin) + 1;
                PromedioPorDia = dias > 0 ? TotalIngresos / dias : 0;

                // Notificar cambios en propiedades formateadas
                OnPropertyChanged(nameof(TotalIngresosFormateado));
                OnPropertyChanged(nameof(PromedioPorDiaFormateado));

                // Cargar gráfico de evolución
                await CargarGraficoEvolucionAsync();

                StatusMessage = $"Estadísticas actualizadas - {DateTime.Now:HH:mm:ss}";
                _logger.Information("Estadísticas cargadas exitosamente");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar estadísticas: {ex.Message}";
                _logger.Error(ex, "Error al cargar estadísticas");
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Carga el gráfico de evolución de ingresos
        /// </summary>
        private async Task CargarGraficoEvolucionAsync()
        {
            try
            {
                int diasGrafico = DateTimeHelper.DiferenciaEnDias(FechaInicio, FechaFin);
                if (diasGrafico > 30) diasGrafico = 30; // Limitar a 30 días

                var datos = await _dataService.ObtenerIngresosPorDiaAsync(diasGrafico);

                var valores = new ChartValues<decimal>();
                var labels = new string[datos.Count];

                for (int i = 0; i < datos.Count; i++)
                {
                    valores.Add(datos[i].Value);
                    labels[i] = datos[i].Label;
                }

                EvolucionIngresosSeries.Clear();
                EvolucionIngresosSeries.Add(new LineSeries
                {
                    Title = "Ingresos Diarios",
                    Values = valores,
                    Fill = System.Windows.Media.Brushes.Transparent,
                    Stroke = System.Windows.Media.Brushes.Blue,
                    StrokeThickness = 3,
                    PointGeometry = DefaultGeometries.Circle,
                    PointGeometrySize = 8
                });

                EvolucionIngresosLabels = labels;
                OnPropertyChanged(nameof(EvolucionIngresosLabels));

                _logger.Debug("Gráfico de evolución cargado");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al cargar gráfico de evolución");
            }
        }
    }
}
