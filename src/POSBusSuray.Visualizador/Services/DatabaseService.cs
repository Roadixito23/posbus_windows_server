using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Npgsql;
using POSBusSuray.Visualizador.Models;
using Serilog;

namespace POSBusSuray.Visualizador.Services
{
    /// <summary>
    /// Servicio para acceso a la base de datos PostgreSQL
    /// </summary>
    public class DatabaseService : IDataService
    {
        private readonly string _connectionString;
        private readonly ILogger _logger;

        /// <summary>
        /// Constructor del servicio de base de datos
        /// </summary>
        /// <param name="databaseConfig">Configuración de la conexión</param>
        public DatabaseService(DatabaseConfiguration databaseConfig)
        {
            _connectionString = databaseConfig.GetConnectionString();
            _logger = Log.ForContext<DatabaseService>();
        }

        /// <summary>
        /// Verifica la conexión a la base de datos
        /// </summary>
        public async Task<bool> ProbarConexionAsync()
        {
            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();
                _logger.Information("Conexión a base de datos establecida correctamente");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al probar conexión a base de datos");
                return false;
            }
        }

        /// <summary>
        /// Obtiene todos los cierres de caja ordenados por fecha descendente
        /// </summary>
        public async Task<List<CierreCaja>> ObtenerTodosCierresAsync()
        {
            var cierres = new List<CierreCaja>();

            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
                    SELECT id, fecha_cierre, total_ingresos, total_transacciones,
                           pdf_path, dispositivo_origen, sincronizado_en
                    FROM cierres_caja
                    ORDER BY sincronizado_en DESC
                    LIMIT 100";

                using var command = new NpgsqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    cierres.Add(MapearCierreCaja(reader));
                }

                _logger.Information($"Se obtuvieron {cierres.Count} cierres de caja");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener cierres de caja");
                throw;
            }

            return cierres;
        }

        /// <summary>
        /// Obtiene cierres de caja filtrados por rango de fechas
        /// </summary>
        public async Task<List<CierreCaja>> ObtenerCierresPorFechaAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            var cierres = new List<CierreCaja>();

            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
                    SELECT id, fecha_cierre, total_ingresos, total_transacciones,
                           pdf_path, dispositivo_origen, sincronizado_en
                    FROM cierres_caja
                    WHERE fecha_cierre::date BETWEEN @fechaInicio AND @fechaFin
                    ORDER BY fecha_cierre DESC";

                using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("fechaInicio", fechaInicio.Date);
                command.Parameters.AddWithValue("fechaFin", fechaFin.Date);

                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    cierres.Add(MapearCierreCaja(reader));
                }

                _logger.Information($"Se obtuvieron {cierres.Count} cierres entre {fechaInicio:dd/MM/yyyy} y {fechaFin:dd/MM/yyyy}");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error al obtener cierres por fecha: {fechaInicio} - {fechaFin}");
                throw;
            }

            return cierres;
        }

        /// <summary>
        /// Obtiene un cierre de caja por su ID
        /// </summary>
        public async Task<CierreCaja?> ObtenerCierrePorIdAsync(int id)
        {
            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
                    SELECT id, fecha_cierre, total_ingresos, total_transacciones,
                           pdf_path, dispositivo_origen, sincronizado_en
                    FROM cierres_caja
                    WHERE id = @id";

                using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("id", id);

                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    _logger.Information($"Cierre {id} encontrado");
                    return MapearCierreCaja(reader);
                }

                _logger.Warning($"Cierre {id} no encontrado");
                return null;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error al obtener cierre por ID: {id}");
                throw;
            }
        }

        /// <summary>
        /// Obtiene cierres de caja de un dispositivo específico
        /// </summary>
        public async Task<List<CierreCaja>> ObtenerCierresPorDispositivoAsync(string dispositivoOrigen)
        {
            var cierres = new List<CierreCaja>();

            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
                    SELECT id, fecha_cierre, total_ingresos, total_transacciones,
                           pdf_path, dispositivo_origen, sincronizado_en
                    FROM cierres_caja
                    WHERE dispositivo_origen = @dispositivo
                    ORDER BY fecha_cierre DESC";

                using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("dispositivo", dispositivoOrigen);

                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    cierres.Add(MapearCierreCaja(reader));
                }

                _logger.Information($"Se obtuvieron {cierres.Count} cierres del dispositivo {dispositivoOrigen}");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error al obtener cierres por dispositivo: {dispositivoOrigen}");
                throw;
            }

            return cierres;
        }

        /// <summary>
        /// Obtiene todas las transacciones de un cierre específico
        /// </summary>
        public async Task<List<Transaccion>> ObtenerTransaccionesPorCierreAsync(int cierreId)
        {
            var transacciones = new List<Transaccion>();

            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
                    SELECT id, fecha, hora, nombre_pasaje, valor, comprobante,
                           cierre_id, dispositivo_origen, sincronizado_en
                    FROM transacciones
                    WHERE cierre_id = @cierreId
                    ORDER BY fecha DESC, hora DESC";

                using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("cierreId", cierreId);

                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    transacciones.Add(MapearTransaccion(reader));
                }

                _logger.Information($"Se obtuvieron {transacciones.Count} transacciones del cierre {cierreId}");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error al obtener transacciones del cierre: {cierreId}");
                throw;
            }

            return transacciones;
        }

        /// <summary>
        /// Obtiene el desglose de ventas por tipo de pasaje para un cierre
        /// </summary>
        public async Task<List<DesglosePasaje>> ObtenerDesglosePorCierreAsync(int cierreId)
        {
            var desglose = new List<DesglosePasaje>();

            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        nombre_pasaje,
                        COUNT(*) as cantidad,
                        AVG(valor) as tarifa_unitaria,
                        SUM(valor) as subtotal
                    FROM transacciones
                    WHERE cierre_id = @cierreId
                    GROUP BY nombre_pasaje
                    ORDER BY subtotal DESC";

                using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("cierreId", cierreId);

                using var reader = await command.ExecuteReaderAsync();

                decimal totalGeneral = 0;

                while (await reader.ReadAsync())
                {
                    var item = new DesglosePasaje
                    {
                        TipoPasaje = reader.GetString(0),
                        Cantidad = reader.GetInt32(1),
                        TarifaUnitaria = reader.GetDecimal(2),
                    };
                    totalGeneral += item.Subtotal;
                    desglose.Add(item);
                }

                // Calcular porcentajes
                foreach (var item in desglose)
                {
                    item.Porcentaje = totalGeneral > 0 ? (item.Subtotal / totalGeneral) * 100 : 0;
                }

                _logger.Information($"Se obtuvo el desglose de {desglose.Count} tipos de pasaje");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error al obtener desglose del cierre: {cierreId}");
                throw;
            }

            return desglose;
        }

        /// <summary>
        /// Obtiene estadísticas del dashboard para una fecha específica
        /// </summary>
        public async Task<DashboardStats> ObtenerEstadisticasDiaAsync(DateTime fecha)
        {
            var stats = new DashboardStats();

            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                // Obtener estadísticas del día
                string query = @"
                    SELECT
                        COALESCE(SUM(total_ingresos), 0) as total_ingresos,
                        COUNT(*) as numero_cierres,
                        COALESCE(SUM(total_transacciones), 0) as total_transacciones
                    FROM cierres_caja
                    WHERE fecha_cierre::date = @fecha";

                using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("fecha", fecha.Date);

                using var reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    stats.TotalIngresosDia = reader.GetDecimal(0);
                    stats.NumeroCierresDia = reader.GetInt32(1);
                    stats.TotalTransaccionesDia = reader.GetInt32(2);
                }

                reader.Close();

                // Obtener última sincronización
                string queryUltima = @"
                    SELECT MAX(sincronizado_en)
                    FROM cierres_caja";

                using var commandUltima = new NpgsqlCommand(queryUltima, connection);
                var ultimaSync = await commandUltima.ExecuteScalarAsync();

                if (ultimaSync != DBNull.Value)
                {
                    stats.UltimaSincronizacion = (DateTime)ultimaSync;
                }

                stats.ConexionActiva = true;

                _logger.Information($"Estadísticas obtenidas para {fecha:dd/MM/yyyy}");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error al obtener estadísticas del día: {fecha}");
                stats.ConexionActiva = false;
                throw;
            }

            return stats;
        }

        /// <summary>
        /// Obtiene datos para el gráfico de ingresos por día
        /// </summary>
        public async Task<List<ChartData>> ObtenerIngresosPorDiaAsync(int dias)
        {
            var chartData = new List<ChartData>();

            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
                    SELECT
                        fecha_cierre::date as fecha,
                        SUM(total_ingresos) as total
                    FROM cierres_caja
                    WHERE fecha_cierre::date >= CURRENT_DATE - @dias
                    GROUP BY fecha_cierre::date
                    ORDER BY fecha_cierre::date";

                using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("dias", dias);

                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    chartData.Add(new ChartData
                    {
                        Fecha = reader.GetDateTime(0),
                        Label = reader.GetDateTime(0).ToString("dd/MM"),
                        Value = reader.GetDecimal(1)
                    });
                }

                _logger.Information($"Se obtuvieron datos de {chartData.Count} días para el gráfico");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error al obtener ingresos por día: {dias}");
                throw;
            }

            return chartData;
        }

        /// <summary>
        /// Obtiene todas las tarifas activas
        /// </summary>
        public async Task<List<Tarifa>> ObtenerTarifasAsync()
        {
            var tarifas = new List<Tarifa>();

            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
                    SELECT id, nombre, precio, orden, activo, actualizado_en
                    FROM tarifas
                    WHERE activo = 1
                    ORDER BY orden";

                using var command = new NpgsqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    tarifas.Add(MapearTarifa(reader));
                }

                _logger.Information($"Se obtuvieron {tarifas.Count} tarifas activas");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener tarifas");
                throw;
            }

            return tarifas;
        }

        /// <summary>
        /// Obtiene todas las tarifas dominicales activas
        /// </summary>
        public async Task<List<TarifaDomingo>> ObtenerTarifasDomingoAsync()
        {
            var tarifas = new List<TarifaDomingo>();

            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
                    SELECT id, nombre, precio, orden, activo, actualizado_en
                    FROM tarifas_domingo
                    WHERE activo = 1
                    ORDER BY orden";

                using var command = new NpgsqlCommand(query, connection);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    tarifas.Add(MapearTarifaDomingo(reader));
                }

                _logger.Information($"Se obtuvieron {tarifas.Count} tarifas dominicales activas");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener tarifas dominicales");
                throw;
            }

            return tarifas;
        }

        /// <summary>
        /// Obtiene la fecha de la última sincronización
        /// </summary>
        public async Task<DateTime?> ObtenerUltimaSincronizacionAsync()
        {
            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = "SELECT MAX(sincronizado_en) FROM cierres_caja";

                using var command = new NpgsqlCommand(query, connection);
                var result = await command.ExecuteScalarAsync();

                if (result != null && result != DBNull.Value)
                {
                    return (DateTime)result;
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener última sincronización");
                throw;
            }
        }

        /// <summary>
        /// Obtiene el total de ingresos entre dos fechas
        /// </summary>
        public async Task<decimal> ObtenerTotalIngresosAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
                    SELECT COALESCE(SUM(total_ingresos), 0)
                    FROM cierres_caja
                    WHERE fecha_cierre::date BETWEEN @fechaInicio AND @fechaFin";

                using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("fechaInicio", fechaInicio.Date);
                command.Parameters.AddWithValue("fechaFin", fechaFin.Date);

                var result = await command.ExecuteScalarAsync();
                return Convert.ToDecimal(result);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error al obtener total de ingresos: {fechaInicio} - {fechaFin}");
                throw;
            }
        }

        /// <summary>
        /// Obtiene el conteo de transacciones entre dos fechas
        /// </summary>
        public async Task<int> ObtenerTotalTransaccionesAsync(DateTime fechaInicio, DateTime fechaFin)
        {
            try
            {
                using var connection = new NpgsqlConnection(_connectionString);
                await connection.OpenAsync();

                string query = @"
                    SELECT COALESCE(SUM(total_transacciones), 0)
                    FROM cierres_caja
                    WHERE fecha_cierre::date BETWEEN @fechaInicio AND @fechaFin";

                using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("fechaInicio", fechaInicio.Date);
                command.Parameters.AddWithValue("fechaFin", fechaFin.Date);

                var result = await command.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error al obtener total de transacciones: {fechaInicio} - {fechaFin}");
                throw;
            }
        }

        #region Métodos auxiliares de mapeo

        private CierreCaja MapearCierreCaja(NpgsqlDataReader reader)
        {
            return new CierreCaja
            {
                Id = reader.GetInt32(0),
                FechaCierre = reader.GetString(1),
                TotalIngresos = reader.GetDecimal(2),
                TotalTransacciones = reader.GetInt32(3),
                PdfPath = reader.IsDBNull(4) ? null : reader.GetString(4),
                DispositivoOrigen = reader.GetString(5),
                SincronizadoEn = reader.GetDateTime(6)
            };
        }

        private Transaccion MapearTransaccion(NpgsqlDataReader reader)
        {
            return new Transaccion
            {
                Id = reader.GetInt32(0),
                Fecha = reader.GetString(1),
                Hora = reader.GetString(2),
                NombrePasaje = reader.GetString(3),
                Valor = reader.GetDecimal(4),
                Comprobante = reader.GetString(5),
                CierreId = reader.GetInt32(6),
                DispositivoOrigen = reader.GetString(7),
                SincronizadoEn = reader.GetDateTime(8)
            };
        }

        private Tarifa MapearTarifa(NpgsqlDataReader reader)
        {
            return new Tarifa
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Precio = reader.GetDecimal(2),
                Orden = reader.GetInt32(3),
                Activo = reader.GetInt32(4),
                ActualizadoEn = reader.GetDateTime(5)
            };
        }

        private TarifaDomingo MapearTarifaDomingo(NpgsqlDataReader reader)
        {
            return new TarifaDomingo
            {
                Id = reader.GetInt32(0),
                Nombre = reader.GetString(1),
                Precio = reader.GetDecimal(2),
                Orden = reader.GetInt32(3),
                Activo = reader.GetInt32(4),
                ActualizadoEn = reader.GetDateTime(5)
            };
        }

        #endregion
    }
}
