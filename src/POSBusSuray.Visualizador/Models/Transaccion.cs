using System;

namespace POSBusSuray.Visualizador.Models
{
    /// <summary>
    /// Modelo que representa una transacción de venta de pasaje
    /// </summary>
    public class Transaccion
    {
        /// <summary>
        /// Identificador único de la transacción
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Fecha de la transacción (formato: 'YYYY-MM-DD')
        /// </summary>
        public string Fecha { get; set; } = string.Empty;

        /// <summary>
        /// Hora de la transacción (formato: 'HH:MM:SS')
        /// </summary>
        public string Hora { get; set; } = string.Empty;

        /// <summary>
        /// Nombre del tipo de pasaje (ej: 'Público General', 'Escolar General')
        /// </summary>
        public string NombrePasaje { get; set; } = string.Empty;

        /// <summary>
        /// Valor del pasaje en pesos chilenos
        /// </summary>
        public decimal Valor { get; set; }

        /// <summary>
        /// Número del comprobante/ticket
        /// </summary>
        public string Comprobante { get; set; } = string.Empty;

        /// <summary>
        /// ID del cierre al que pertenece esta transacción
        /// </summary>
        public int CierreId { get; set; }

        /// <summary>
        /// Identificador del dispositivo que registró la venta
        /// </summary>
        public string DispositivoOrigen { get; set; } = string.Empty;

        /// <summary>
        /// Fecha y hora en que la transacción fue sincronizada con el servidor
        /// </summary>
        public DateTime SincronizadoEn { get; set; }

        /// <summary>
        /// Fecha y hora combinadas para mostrar
        /// </summary>
        public string FechaHoraCompleta => $"{Fecha} {Hora}";

        /// <summary>
        /// Fecha formateada para visualización
        /// </summary>
        public string FechaFormateada
        {
            get
            {
                if (DateTime.TryParse(Fecha, out DateTime fecha))
                {
                    return fecha.ToString("dd/MM/yyyy");
                }
                return Fecha;
            }
        }

        /// <summary>
        /// Valor formateado como moneda chilena
        /// </summary>
        public string ValorFormateado => $"${Valor:N0}";
    }
}
