using System;

namespace POSBusSuray.Visualizador.Models
{
    /// <summary>
    /// Modelo que representa una tarifa de pasaje
    /// </summary>
    public class Tarifa
    {
        /// <summary>
        /// Identificador único de la tarifa
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre del tipo de pasaje (único)
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Precio del pasaje en pesos chilenos
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// Orden de visualización en la lista
        /// </summary>
        public int Orden { get; set; }

        /// <summary>
        /// Estado de la tarifa (1 = activa, 0 = inactiva)
        /// </summary>
        public int Activo { get; set; }

        /// <summary>
        /// Fecha y hora de la última actualización
        /// </summary>
        public DateTime ActualizadoEn { get; set; }

        /// <summary>
        /// Indica si la tarifa está activa
        /// </summary>
        public bool EstaActiva => Activo == 1;

        /// <summary>
        /// Precio formateado como moneda chilena
        /// </summary>
        public string PrecioFormateado => $"${Precio:N0}";
    }

    /// <summary>
    /// Modelo que representa una tarifa dominical (precios especiales para domingos)
    /// </summary>
    public class TarifaDomingo
    {
        /// <summary>
        /// Identificador único de la tarifa dominical
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Nombre del tipo de pasaje (único)
        /// </summary>
        public string Nombre { get; set; } = string.Empty;

        /// <summary>
        /// Precio especial para domingos en pesos chilenos
        /// </summary>
        public decimal Precio { get; set; }

        /// <summary>
        /// Orden de visualización en la lista
        /// </summary>
        public int Orden { get; set; }

        /// <summary>
        /// Estado de la tarifa (1 = activa, 0 = inactiva)
        /// </summary>
        public int Activo { get; set; }

        /// <summary>
        /// Fecha y hora de la última actualización
        /// </summary>
        public DateTime ActualizadoEn { get; set; }

        /// <summary>
        /// Indica si la tarifa está activa
        /// </summary>
        public bool EstaActiva => Activo == 1;

        /// <summary>
        /// Precio formateado como moneda chilena
        /// </summary>
        public string PrecioFormateado => $"${Precio:N0}";
    }
}
