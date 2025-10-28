using System;

namespace POSBusSuray.Visualizador.Models
{
    /// <summary>
    /// Modelo que representa un cierre de caja sincronizado desde la aplicación móvil
    /// </summary>
    public class CierreCaja
    {
        /// <summary>
        /// Identificador único del cierre
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Fecha y hora en que se realizó el cierre (formato: 'YYYY-MM-DD HH:MM:SS')
        /// </summary>
        public string FechaCierre { get; set; } = string.Empty;

        /// <summary>
        /// Total de ingresos del cierre en pesos chilenos
        /// </summary>
        public decimal TotalIngresos { get; set; }

        /// <summary>
        /// Cantidad total de transacciones registradas en el cierre
        /// </summary>
        public int TotalTransacciones { get; set; }

        /// <summary>
        /// Ruta del archivo PDF generado para el cierre
        /// </summary>
        public string? PdfPath { get; set; }

        /// <summary>
        /// Identificador del dispositivo que generó el cierre
        /// </summary>
        public string DispositivoOrigen { get; set; } = string.Empty;

        /// <summary>
        /// Fecha y hora en que el cierre fue sincronizado con el servidor
        /// </summary>
        public DateTime SincronizadoEn { get; set; }

        /// <summary>
        /// Promedio de valor por transacción
        /// </summary>
        public decimal PromedioTransaccion => TotalTransacciones > 0
            ? TotalIngresos / TotalTransacciones
            : 0;

        /// <summary>
        /// Fecha del cierre formateada para mostrar
        /// </summary>
        public string FechaCierreFormateada
        {
            get
            {
                if (DateTime.TryParse(FechaCierre, out DateTime fecha))
                {
                    return fecha.ToString("dd/MM/yyyy HH:mm:ss");
                }
                return FechaCierre;
            }
        }

        /// <summary>
        /// Total de ingresos formateado como moneda chilena
        /// </summary>
        public string TotalIngresosFormateado => $"${TotalIngresos:N0}";
    }
}
