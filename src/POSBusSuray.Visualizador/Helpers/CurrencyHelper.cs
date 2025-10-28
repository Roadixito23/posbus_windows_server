using System;
using System.Globalization;

namespace POSBusSuray.Visualizador.Helpers
{
    /// <summary>
    /// Helper para formateo de moneda chilena (CLP)
    /// </summary>
    public static class CurrencyHelper
    {
        private static readonly CultureInfo _culturaCL = new CultureInfo("es-CL");
        private static readonly NumberFormatInfo _formatoCLP;

        static CurrencyHelper()
        {
            // Configurar formato específico para pesos chilenos
            _formatoCLP = (NumberFormatInfo)_culturaCL.NumberFormat.Clone();
            _formatoCLP.CurrencySymbol = "$";
            _formatoCLP.CurrencyDecimalDigits = 0; // Pesos no usan decimales
            _formatoCLP.CurrencyGroupSeparator = ".";
            _formatoCLP.NumberGroupSeparator = ".";
            _formatoCLP.NumberDecimalDigits = 0;
        }

        /// <summary>
        /// Formatea un valor decimal como moneda chilena (ej: $3.600)
        /// </summary>
        /// <param name="valor">Valor a formatear</param>
        /// <returns>String formateado como $3.600</returns>
        public static string FormatearPesosChilenos(decimal valor)
        {
            return string.Format(_formatoCLP, "${0:N0}", valor);
        }

        /// <summary>
        /// Formatea un valor double como moneda chilena
        /// </summary>
        /// <param name="valor">Valor a formatear</param>
        /// <returns>String formateado como $3.600</returns>
        public static string FormatearPesosChilenos(double valor)
        {
            return FormatearPesosChilenos((decimal)valor);
        }

        /// <summary>
        /// Formatea un valor int como moneda chilena
        /// </summary>
        /// <param name="valor">Valor a formatear</param>
        /// <returns>String formateado como $3.600</returns>
        public static string FormatearPesosChilenos(int valor)
        {
            return FormatearPesosChilenos((decimal)valor);
        }

        /// <summary>
        /// Formatea un valor como moneda chilena sin el símbolo $
        /// </summary>
        /// <param name="valor">Valor a formatear</param>
        /// <returns>String formateado como 3.600</returns>
        public static string FormatearSinSimbolo(decimal valor)
        {
            return valor.ToString("N0", _formatoCLP);
        }

        /// <summary>
        /// Formatea un valor como moneda con decimales (útil para promedios)
        /// </summary>
        /// <param name="valor">Valor a formatear</param>
        /// <param name="decimales">Cantidad de decimales (default 2)</param>
        /// <returns>String formateado como $3.600,50</returns>
        public static string FormatearConDecimales(decimal valor, int decimales = 2)
        {
            var formatoTemp = (NumberFormatInfo)_formatoCLP.Clone();
            formatoTemp.NumberDecimalDigits = decimales;
            formatoTemp.NumberDecimalSeparator = ",";

            return string.Format(formatoTemp, "${0:N" + decimales + "}", valor);
        }

        /// <summary>
        /// Parsea un string con formato de moneda chilena a decimal
        /// </summary>
        /// <param name="valorString">String con el valor (ej: "$3.600" o "3.600")</param>
        /// <returns>Valor decimal parseado o null si falla</returns>
        public static decimal? ParsearPesosChilenos(string valorString)
        {
            if (string.IsNullOrWhiteSpace(valorString))
                return null;

            // Limpiar el string
            valorString = valorString.Trim()
                .Replace("$", "")
                .Replace(".", "")
                .Replace(",", ".");

            if (decimal.TryParse(valorString, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal resultado))
            {
                return resultado;
            }

            return null;
        }

        /// <summary>
        /// Formatea un valor grande con abreviación (ej: 1.5M para millones)
        /// </summary>
        /// <param name="valor">Valor a formatear</param>
        /// <returns>String abreviado como $1.5M</returns>
        public static string FormatearAbreviado(decimal valor)
        {
            if (Math.Abs(valor) >= 1000000000)
                return $"${valor / 1000000000:N1}B"; // Miles de millones

            if (Math.Abs(valor) >= 1000000)
                return $"${valor / 1000000:N1}M"; // Millones

            if (Math.Abs(valor) >= 1000)
                return $"${valor / 1000:N1}K"; // Miles

            return FormatearPesosChilenos(valor);
        }

        /// <summary>
        /// Formatea un porcentaje
        /// </summary>
        /// <param name="valor">Valor del porcentaje (0-100)</param>
        /// <param name="decimales">Cantidad de decimales (default 1)</param>
        /// <returns>String formateado como 25.5%</returns>
        public static string FormatearPorcentaje(decimal valor, int decimales = 1)
        {
            return valor.ToString($"N{decimales}", _formatoCLP) + "%";
        }

        /// <summary>
        /// Calcula el porcentaje que representa un valor del total
        /// </summary>
        /// <param name="valor">Valor parcial</param>
        /// <param name="total">Valor total</param>
        /// <returns>Porcentaje (0-100)</returns>
        public static decimal CalcularPorcentaje(decimal valor, decimal total)
        {
            if (total == 0)
                return 0;

            return (valor / total) * 100;
        }

        /// <summary>
        /// Redondea un valor a pesos chilenos (sin decimales)
        /// </summary>
        /// <param name="valor">Valor a redondear</param>
        /// <returns>Valor redondeado</returns>
        public static decimal RedondearPesos(decimal valor)
        {
            return Math.Round(valor, 0, MidpointRounding.AwayFromZero);
        }

        /// <summary>
        /// Suma una lista de valores y los formatea
        /// </summary>
        /// <param name="valores">Lista de valores a sumar</param>
        /// <returns>Suma formateada como moneda</returns>
        public static string SumarYFormatear(params decimal[] valores)
        {
            decimal suma = 0;
            foreach (var valor in valores)
            {
                suma += valor;
            }
            return FormatearPesosChilenos(suma);
        }

        /// <summary>
        /// Valida si un string representa un valor monetario válido
        /// </summary>
        /// <param name="valorString">String a validar</param>
        /// <returns>True si es válido, False en caso contrario</returns>
        public static bool EsValorMonetarioValido(string valorString)
        {
            return ParsearPesosChilenos(valorString).HasValue;
        }

        /// <summary>
        /// Compara dos valores monetarios y retorna un texto descriptivo
        /// </summary>
        /// <param name="valorActual">Valor actual</param>
        /// <param name="valorAnterior">Valor anterior</param>
        /// <returns>Texto descriptivo (ej: "+$500 (15.5%)")</returns>
        public static string CompararValores(decimal valorActual, decimal valorAnterior)
        {
            if (valorAnterior == 0)
                return "N/A";

            decimal diferencia = valorActual - valorAnterior;
            decimal porcentaje = CalcularPorcentaje(diferencia, valorAnterior);

            string signo = diferencia >= 0 ? "+" : "";
            return $"{signo}{FormatearPesosChilenos(diferencia)} ({signo}{FormatearPorcentaje(porcentaje)})";
        }

        /// <summary>
        /// Obtiene el símbolo de la moneda
        /// </summary>
        public static string SimboloMoneda => _formatoCLP.CurrencySymbol;

        /// <summary>
        /// Obtiene el separador de miles
        /// </summary>
        public static string SeparadorMiles => _formatoCLP.NumberGroupSeparator;
    }
}
