using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using POSBusSuray.Visualizador.Helpers;
using POSBusSuray.Visualizador.Models;
using POSBusSuray.Visualizador.Services;
using Serilog;

namespace POSBusSuray.Visualizador.ViewModels
{
    /// <summary>
    /// ViewModel para la lista de cierres de caja
    /// </summary>
    public class CierresViewModel : BaseViewModel
    {
        private readonly ILogger _logger;
        private readonly IDataService _dataService;
        private readonly ExportService _exportService;

        // Colección de cierres
        private ObservableCollection<CierreCaja> _cierres = new();
        public ObservableCollection<CierreCaja> Cierres
        {
            get => _cierres;
            set => SetProperty(ref _cierres, value);
        }

        private ObservableCollection<CierreCaja> _cierresFiltrados = new();
        public ObservableCollection<CierreCaja> CierresFiltrados
        {
            get => _cierresFiltrados;
            set => SetProperty(ref _cierresFiltrados, value);
        }

        // Filtros
        private DateTime _fechaInicio = DateTime.Today.AddDays(-7);
        public DateTime FechaInicio
        {
            get => _fechaInicio;
            set
            {
                if (SetProperty(ref _fechaInicio, value))
                {
                    AplicarFiltros();
                }
            }
        }

        private DateTime _fechaFin = DateTime.Today;
        public DateTime FechaFin
        {
            get => _fechaFin;
            set
            {
                if (SetProperty(ref _fechaFin, value))
                {
                    AplicarFiltros();
                }
            }
        }

        private string _busquedaTexto = string.Empty;
        public string BusquedaTexto
        {
            get => _busquedaTexto;
            set
            {
                if (SetProperty(ref _busquedaTexto, value))
                {
                    AplicarFiltros();
                }
            }
        }

        private string _dispositivoFiltro = "Todos";
        public string DispositivoFiltro
        {
            get => _dispositivoFiltro;
            set
            {
                if (SetProperty(ref _dispositivoFiltro, value))
                {
                    AplicarFiltros();
                }
            }
        }

        // Cierre seleccionado
        private CierreCaja? _cierreSeleccionado;
        public CierreCaja? CierreSeleccionado
        {
            get => _cierreSeleccionado;
            set => SetProperty(ref _cierreSeleccionado, value);
        }

        // Estadísticas de la lista filtrada
        public int TotalCierresMostrados => CierresFiltrados.Count;
        public decimal TotalIngresosMostrados => CierresFiltrados.Sum(c => c.TotalIngresos);
        public int TotalTransaccionesMostradas => CierresFiltrados.Sum(c => c.TotalTransacciones);

        // Comandos
        public ICommand CargarCierresCommand { get; }
        public ICommand ActualizarCommand { get; }
        public ICommand ExportarExcelCommand { get; }
        public ICommand VerDetalleCommand { get; }
        public ICommand LimpiarFiltrosCommand { get; }

        /// <summary>
        /// Constructor del CierresViewModel
        /// </summary>
        public CierresViewModel(IDataService dataService, ExportService exportService)
        {
            _logger = Log.ForContext<CierresViewModel>();
            _dataService = dataService;
            _exportService = exportService;

            // Inicializar comandos
            CargarCierresCommand = new AsyncRelayCommand(CargarCierresAsync);
            ActualizarCommand = new AsyncRelayCommand(ActualizarCierresAsync);
            ExportarExcelCommand = new AsyncRelayCommand(ExportarAExcelAsync);
            VerDetalleCommand = new RelayCommand(VerDetalle, () => CierreSeleccionado != null);
            LimpiarFiltrosCommand = new RelayCommand(LimpiarFiltros);

            _logger.Information("CierresViewModel inicializado");
        }

        /// <summary>
        /// Carga los cierres de caja desde la base de datos
        /// </summary>
        public async Task CargarCierresAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            ClearMessages();

            try
            {
                _logger.Debug($"Cargando cierres desde {FechaInicio:dd/MM/yyyy} hasta {FechaFin:dd/MM/yyyy}");

                var cierres = await _dataService.ObtenerCierresPorFechaAsync(FechaInicio, FechaFin);

                Cierres.Clear();
                foreach (var cierre in cierres)
                {
                    Cierres.Add(cierre);
                }

                AplicarFiltros();

                StatusMessage = $"{Cierres.Count} cierres cargados - {DateTime.Now:HH:mm:ss}";
                _logger.Information($"Se cargaron {Cierres.Count} cierres");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al cargar cierres: {ex.Message}";
                _logger.Error(ex, "Error al cargar cierres");
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Actualiza la lista de cierres
        /// </summary>
        private async Task ActualizarCierresAsync()
        {
            await CargarCierresAsync();
        }

        /// <summary>
        /// Aplica los filtros a la lista de cierres
        /// </summary>
        private void AplicarFiltros()
        {
            var filtrados = Cierres.AsEnumerable();

            // Filtro por texto de búsqueda (ID)
            if (!string.IsNullOrWhiteSpace(BusquedaTexto))
            {
                if (int.TryParse(BusquedaTexto, out int id))
                {
                    filtrados = filtrados.Where(c => c.Id == id);
                }
            }

            // Filtro por dispositivo
            if (DispositivoFiltro != "Todos" && !string.IsNullOrWhiteSpace(DispositivoFiltro))
            {
                filtrados = filtrados.Where(c => c.DispositivoOrigen == DispositivoFiltro);
            }

            CierresFiltrados.Clear();
            foreach (var cierre in filtrados)
            {
                CierresFiltrados.Add(cierre);
            }

            // Notificar cambios en estadísticas
            OnPropertyChanged(nameof(TotalCierresMostrados));
            OnPropertyChanged(nameof(TotalIngresosMostrados));
            OnPropertyChanged(nameof(TotalTransaccionesMostradas));

            _logger.Debug($"Filtros aplicados: {CierresFiltrados.Count} cierres mostrados");
        }

        /// <summary>
        /// Limpia todos los filtros
        /// </summary>
        private void LimpiarFiltros()
        {
            FechaInicio = DateTime.Today.AddDays(-7);
            FechaFin = DateTime.Today;
            BusquedaTexto = string.Empty;
            DispositivoFiltro = "Todos";

            _logger.Debug("Filtros limpiados");
        }

        /// <summary>
        /// Exporta la lista actual a Excel
        /// </summary>
        private async Task ExportarAExcelAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            ClearMessages();

            try
            {
                _logger.Debug("Exportando cierres a Excel");

                var cierresParaExportar = CierresFiltrados.ToList();

                if (cierresParaExportar.Count == 0)
                {
                    ErrorMessage = "No hay cierres para exportar";
                    return;
                }

                await Task.Run(() =>
                {
                    string filePath = _exportService.ExportarCierresAExcel(cierresParaExportar);
                    StatusMessage = $"Excel exportado: {filePath}";

                    // Abrir el archivo
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = filePath,
                        UseShellExecute = true
                    });
                });

                _logger.Information("Cierres exportados a Excel exitosamente");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Error al exportar: {ex.Message}";
                _logger.Error(ex, "Error al exportar cierres a Excel");
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Muestra el detalle del cierre seleccionado
        /// </summary>
        private void VerDetalle()
        {
            if (CierreSeleccionado == null) return;

            // TODO: Abrir ventana de detalle o cambiar a vista de detalle
            _logger.Information($"Ver detalle del cierre {CierreSeleccionado.Id}");
            MessageBox.Show($"Ver detalle del cierre #{CierreSeleccionado.Id}\n\n" +
                          $"Total: {CierreSeleccionado.TotalIngresosFormateado}\n" +
                          $"Transacciones: {CierreSeleccionado.TotalTransacciones}",
                          "Detalle de Cierre",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }
    }
}
