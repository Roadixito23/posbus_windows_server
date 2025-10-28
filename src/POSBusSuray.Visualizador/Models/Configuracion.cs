using System;

namespace POSBusSuray.Visualizador.Models
{
    /// <summary>
    /// Modelo de configuración de la conexión a base de datos
    /// </summary>
    public class DatabaseConfiguration
    {
        /// <summary>
        /// Dirección del servidor PostgreSQL
        /// </summary>
        public string Host { get; set; } = "api.danteaguerorodriguez.work";

        /// <summary>
        /// Puerto del servidor PostgreSQL
        /// </summary>
        public int Port { get; set; } = 5432;

        /// <summary>
        /// Nombre de la base de datos
        /// </summary>
        public string Database { get; set; } = "posbus_suray";

        /// <summary>
        /// Nombre de usuario para la conexión
        /// </summary>
        public string Username { get; set; } = "posbus_user";

        /// <summary>
        /// Contraseña para la conexión
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// Modo SSL (Prefer, Require, Disable)
        /// </summary>
        public string SslMode { get; set; } = "Prefer";

        /// <summary>
        /// Timeout de conexión en segundos
        /// </summary>
        public int Timeout { get; set; } = 30;

        /// <summary>
        /// Genera la cadena de conexión completa
        /// </summary>
        public string GetConnectionString()
        {
            return $"Host={Host};Port={Port};Database={Database};Username={Username};Password={Password};SSL Mode={SslMode};Timeout={Timeout};";
        }
    }

    /// <summary>
    /// Modelo de configuración general de la aplicación
    /// </summary>
    public class AppSettings
    {
        /// <summary>
        /// Intervalo de actualización automática en segundos
        /// </summary>
        public int AutoRefreshInterval { get; set; } = 300; // 5 minutos por defecto

        /// <summary>
        /// Tema de la aplicación (Light, Dark)
        /// </summary>
        public string Theme { get; set; } = "Light";

        /// <summary>
        /// Tamaño del caché de registros
        /// </summary>
        public int CacheSize { get; set; } = 100;

        /// <summary>
        /// Formato de fecha para visualización
        /// </summary>
        public string DateFormat { get; set; } = "dd/MM/yyyy";

        /// <summary>
        /// Formato de moneda (CLP para peso chileno)
        /// </summary>
        public string CurrencyFormat { get; set; } = "CLP";

        /// <summary>
        /// Zona horaria de la aplicación
        /// </summary>
        public string TimeZone { get; set; } = "America/Santiago";
    }

    /// <summary>
    /// Modelo de configuración para exportación de datos
    /// </summary>
    public class ExportSettings
    {
        /// <summary>
        /// Ruta de la plantilla de Excel
        /// </summary>
        public string ExcelTemplate { get; set; } = "templates/cierre_template.xlsx";

        /// <summary>
        /// Ruta del logo para PDF
        /// </summary>
        public string PdfLogoPath { get; set; } = "resources/logo.png";

        /// <summary>
        /// Ruta por defecto para exportaciones
        /// </summary>
        public string DefaultExportPath { get; set; } = "exports/";
    }

    /// <summary>
    /// Modelo de configuración completa de la aplicación
    /// </summary>
    public class AppConfiguration
    {
        /// <summary>
        /// Configuración de conexión a base de datos
        /// </summary>
        public DatabaseConfiguration DatabaseConnection { get; set; } = new();

        /// <summary>
        /// Configuración general de la aplicación
        /// </summary>
        public AppSettings AppSettings { get; set; } = new();

        /// <summary>
        /// Configuración de exportación
        /// </summary>
        public ExportSettings Export { get; set; } = new();
    }

    /// <summary>
    /// Modelo para estadísticas del dashboard
    /// </summary>
    public class DashboardStats
    {
        /// <summary>
        /// Total de ingresos del día
        /// </summary>
        public decimal TotalIngresosDia { get; set; }

        /// <summary>
        /// Número de cierres del día
        /// </summary>
        public int NumeroCierresDia { get; set; }

        /// <summary>
        /// Total de transacciones del día
        /// </summary>
        public int TotalTransaccionesDia { get; set; }

        /// <summary>
        /// Promedio por transacción del día
        /// </summary>
        public decimal PromedioTransaccion => TotalTransaccionesDia > 0
            ? TotalIngresosDia / TotalTransaccionesDia
            : 0;

        /// <summary>
        /// Última fecha de sincronización
        /// </summary>
        public DateTime? UltimaSincronizacion { get; set; }

        /// <summary>
        /// Estado de conexión
        /// </summary>
        public bool ConexionActiva { get; set; }
    }

    /// <summary>
    /// Modelo para datos de gráficos
    /// </summary>
    public class ChartData
    {
        /// <summary>
        /// Etiqueta del dato
        /// </summary>
        public string Label { get; set; } = string.Empty;

        /// <summary>
        /// Valor numérico
        /// </summary>
        public decimal Value { get; set; }

        /// <summary>
        /// Fecha asociada (opcional)
        /// </summary>
        public DateTime? Fecha { get; set; }
    }

    /// <summary>
    /// Modelo para desglose de ventas por tipo de pasaje
    /// </summary>
    public class DesglosePasaje
    {
        /// <summary>
        /// Nombre del tipo de pasaje
        /// </summary>
        public string TipoPasaje { get; set; } = string.Empty;

        /// <summary>
        /// Cantidad vendida
        /// </summary>
        public int Cantidad { get; set; }

        /// <summary>
        /// Tarifa unitaria
        /// </summary>
        public decimal TarifaUnitaria { get; set; }

        /// <summary>
        /// Subtotal (Cantidad × TarifaUnitaria)
        /// </summary>
        public decimal Subtotal => Cantidad * TarifaUnitaria;

        /// <summary>
        /// Porcentaje del total
        /// </summary>
        public decimal Porcentaje { get; set; }

        /// <summary>
        /// Subtotal formateado
        /// </summary>
        public string SubtotalFormateado => $"${Subtotal:N0}";
    }
}
