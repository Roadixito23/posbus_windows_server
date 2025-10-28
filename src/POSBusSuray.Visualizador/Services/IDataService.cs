using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using POSBusSuray.Visualizador.Models;

namespace POSBusSuray.Visualizador.Services
{
    /// <summary>
    /// Interfaz para el servicio de acceso a datos
    /// </summary>
    public interface IDataService
    {
        /// <summary>
        /// Verifica la conexión a la base de datos
        /// </summary>
        /// <returns>True si la conexión es exitosa, False en caso contrario</returns>
        Task<bool> ProbarConexionAsync();

        /// <summary>
        /// Obtiene todos los cierres de caja
        /// </summary>
        /// <returns>Lista de cierres de caja</returns>
        Task<List<CierreCaja>> ObtenerTodosCierresAsync();

        /// <summary>
        /// Obtiene cierres de caja filtrados por rango de fechas
        /// </summary>
        /// <param name="fechaInicio">Fecha de inicio del rango</param>
        /// <param name="fechaFin">Fecha de fin del rango</param>
        /// <returns>Lista de cierres filtrados</returns>
        Task<List<CierreCaja>> ObtenerCierresPorFechaAsync(DateTime fechaInicio, DateTime fechaFin);

        /// <summary>
        /// Obtiene un cierre de caja por su ID
        /// </summary>
        /// <param name="id">ID del cierre</param>
        /// <returns>Cierre de caja encontrado o null</returns>
        Task<CierreCaja?> ObtenerCierrePorIdAsync(int id);

        /// <summary>
        /// Obtiene cierres de caja de un dispositivo específico
        /// </summary>
        /// <param name="dispositivoOrigen">Identificador del dispositivo</param>
        /// <returns>Lista de cierres del dispositivo</returns>
        Task<List<CierreCaja>> ObtenerCierresPorDispositivoAsync(string dispositivoOrigen);

        /// <summary>
        /// Obtiene todas las transacciones de un cierre específico
        /// </summary>
        /// <param name="cierreId">ID del cierre</param>
        /// <returns>Lista de transacciones del cierre</returns>
        Task<List<Transaccion>> ObtenerTransaccionesPorCierreAsync(int cierreId);

        /// <summary>
        /// Obtiene el desglose de ventas por tipo de pasaje para un cierre
        /// </summary>
        /// <param name="cierreId">ID del cierre</param>
        /// <returns>Lista con el desglose por tipo de pasaje</returns>
        Task<List<DesglosePasaje>> ObtenerDesglosePorCierreAsync(int cierreId);

        /// <summary>
        /// Obtiene estadísticas del dashboard para una fecha específica
        /// </summary>
        /// <param name="fecha">Fecha para las estadísticas</param>
        /// <returns>Estadísticas del día</returns>
        Task<DashboardStats> ObtenerEstadisticasDiaAsync(DateTime fecha);

        /// <summary>
        /// Obtiene datos para el gráfico de ingresos por día
        /// </summary>
        /// <param name="dias">Número de días hacia atrás</param>
        /// <returns>Lista de datos para el gráfico</returns>
        Task<List<ChartData>> ObtenerIngresosPorDiaAsync(int dias);

        /// <summary>
        /// Obtiene todas las tarifas activas
        /// </summary>
        /// <returns>Lista de tarifas</returns>
        Task<List<Tarifa>> ObtenerTarifasAsync();

        /// <summary>
        /// Obtiene todas las tarifas dominicales activas
        /// </summary>
        /// <returns>Lista de tarifas dominicales</returns>
        Task<List<TarifaDomingo>> ObtenerTarifasDomingoAsync();

        /// <summary>
        /// Obtiene la fecha de la última sincronización
        /// </summary>
        /// <returns>DateTime de la última sincronización o null</returns>
        Task<DateTime?> ObtenerUltimaSincronizacionAsync();

        /// <summary>
        /// Obtiene el total de ingresos entre dos fechas
        /// </summary>
        /// <param name="fechaInicio">Fecha de inicio</param>
        /// <param name="fechaFin">Fecha de fin</param>
        /// <returns>Total de ingresos</returns>
        Task<decimal> ObtenerTotalIngresosAsync(DateTime fechaInicio, DateTime fechaFin);

        /// <summary>
        /// Obtiene el conteo de transacciones entre dos fechas
        /// </summary>
        /// <param name="fechaInicio">Fecha de inicio</param>
        /// <param name="fechaFin">Fecha de fin</param>
        /// <returns>Total de transacciones</returns>
        Task<int> ObtenerTotalTransaccionesAsync(DateTime fechaInicio, DateTime fechaFin);
    }
}
