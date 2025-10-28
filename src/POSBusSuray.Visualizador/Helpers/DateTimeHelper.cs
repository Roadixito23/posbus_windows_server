using System;
using System.Globalization;

namespace POSBusSuray.Visualizador.Helpers
{
    /// <summary>
    /// Helper para manejo y formateo de fechas
    /// </summary>
    public static class DateTimeHelper
    {
        private static readonly CultureInfo _culturaCL = new CultureInfo("es-CL");

        /// <summary>
        /// Formato estándar de fecha para Chile: dd/MM/yyyy
        /// </summary>
        public const string FormatoFecha = "dd/MM/yyyy";

        /// <summary>
        /// Formato estándar de hora: HH:mm:ss
        /// </summary>
        public const string FormatoHora = "HH:mm:ss";

        /// <summary>
        /// Formato estándar de fecha y hora: dd/MM/yyyy HH:mm:ss
        /// </summary>
        public const string FormatoFechaHora = "dd/MM/yyyy HH:mm:ss";

        /// <summary>
        /// Formato de base de datos: yyyy-MM-dd HH:mm:ss
        /// </summary>
        public const string FormatoBaseDatos = "yyyy-MM-dd HH:mm:ss";

        /// <summary>
        /// Formatea una fecha en el formato estándar chileno
        /// </summary>
        /// <param name="fecha">Fecha a formatear</param>
        /// <returns>Fecha formateada como dd/MM/yyyy</returns>
        public static string FormatearFecha(DateTime fecha)
        {
            return fecha.ToString(FormatoFecha, _culturaCL);
        }

        /// <summary>
        /// Formatea una hora en el formato estándar
        /// </summary>
        /// <param name="hora">Hora a formatear</param>
        /// <returns>Hora formateada como HH:mm:ss</returns>
        public static string FormatearHora(DateTime hora)
        {
            return hora.ToString(FormatoHora, _culturaCL);
        }

        /// <summary>
        /// Formatea fecha y hora en el formato estándar chileno
        /// </summary>
        /// <param name="fechaHora">Fecha y hora a formatear</param>
        /// <returns>Fecha y hora formateadas como dd/MM/yyyy HH:mm:ss</returns>
        public static string FormatearFechaHora(DateTime fechaHora)
        {
            return fechaHora.ToString(FormatoFechaHora, _culturaCL);
        }

        /// <summary>
        /// Convierte una fecha a formato de base de datos
        /// </summary>
        /// <param name="fecha">Fecha a convertir</param>
        /// <returns>Fecha en formato yyyy-MM-dd HH:mm:ss</returns>
        public static string ConvertirAFormatoBaseDatos(DateTime fecha)
        {
            return fecha.ToString(FormatoBaseDatos, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Parsea una fecha desde un string
        /// </summary>
        /// <param name="fechaString">String con la fecha</param>
        /// <returns>DateTime parseado o null si falla</returns>
        public static DateTime? ParsearFecha(string fechaString)
        {
            if (string.IsNullOrWhiteSpace(fechaString))
                return null;

            // Intentar con varios formatos
            string[] formatos = { FormatoFecha, FormatoFechaHora, FormatoBaseDatos, "yyyy-MM-dd" };

            foreach (var formato in formatos)
            {
                if (DateTime.TryParseExact(fechaString, formato, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime resultado))
                {
                    return resultado;
                }
            }

            // Intentar parseo genérico
            if (DateTime.TryParse(fechaString, out DateTime resultadoGenerico))
            {
                return resultadoGenerico;
            }

            return null;
        }

        /// <summary>
        /// Obtiene el inicio del día (00:00:00)
        /// </summary>
        /// <param name="fecha">Fecha de referencia</param>
        /// <returns>Fecha con hora 00:00:00</returns>
        public static DateTime InicioDia(DateTime fecha)
        {
            return fecha.Date;
        }

        /// <summary>
        /// Obtiene el fin del día (23:59:59)
        /// </summary>
        /// <param name="fecha">Fecha de referencia</param>
        /// <returns>Fecha con hora 23:59:59</returns>
        public static DateTime FinDia(DateTime fecha)
        {
            return fecha.Date.AddDays(1).AddSeconds(-1);
        }

        /// <summary>
        /// Obtiene el inicio de la semana actual (lunes)
        /// </summary>
        /// <param name="fecha">Fecha de referencia</param>
        /// <returns>Fecha del lunes de la semana</returns>
        public static DateTime InicioSemana(DateTime fecha)
        {
            int diasDesdeInicio = (int)fecha.DayOfWeek - (int)DayOfWeek.Monday;
            if (diasDesdeInicio < 0)
                diasDesdeInicio += 7;
            return fecha.Date.AddDays(-diasDesdeInicio);
        }

        /// <summary>
        /// Obtiene el fin de la semana actual (domingo)
        /// </summary>
        /// <param name="fecha">Fecha de referencia</param>
        /// <returns>Fecha del domingo de la semana</returns>
        public static DateTime FinSemana(DateTime fecha)
        {
            return InicioSemana(fecha).AddDays(6);
        }

        /// <summary>
        /// Obtiene el inicio del mes actual
        /// </summary>
        /// <param name="fecha">Fecha de referencia</param>
        /// <returns>Primer día del mes</returns>
        public static DateTime InicioMes(DateTime fecha)
        {
            return new DateTime(fecha.Year, fecha.Month, 1);
        }

        /// <summary>
        /// Obtiene el fin del mes actual
        /// </summary>
        /// <param name="fecha">Fecha de referencia</param>
        /// <returns>Último día del mes</returns>
        public static DateTime FinMes(DateTime fecha)
        {
            return InicioMes(fecha).AddMonths(1).AddDays(-1);
        }

        /// <summary>
        /// Calcula la diferencia en días entre dos fechas
        /// </summary>
        /// <param name="fechaInicio">Fecha inicial</param>
        /// <param name="fechaFin">Fecha final</param>
        /// <returns>Número de días de diferencia</returns>
        public static int DiferenciaEnDias(DateTime fechaInicio, DateTime fechaFin)
        {
            return (fechaFin.Date - fechaInicio.Date).Days;
        }

        /// <summary>
        /// Obtiene un texto relativo para una fecha (ej: "Hace 2 horas")
        /// </summary>
        /// <param name="fecha">Fecha a evaluar</param>
        /// <returns>Texto descriptivo de la diferencia temporal</returns>
        public static string ObtenerTextoRelativo(DateTime fecha)
        {
            TimeSpan diferencia = DateTime.Now - fecha;

            if (diferencia.TotalMinutes < 1)
                return "Ahora mismo";

            if (diferencia.TotalMinutes < 60)
                return $"Hace {(int)diferencia.TotalMinutes} minuto{((int)diferencia.TotalMinutes != 1 ? "s" : "")}";

            if (diferencia.TotalHours < 24)
                return $"Hace {(int)diferencia.TotalHours} hora{((int)diferencia.TotalHours != 1 ? "s" : "")}";

            if (diferencia.TotalDays < 7)
                return $"Hace {(int)diferencia.TotalDays} día{((int)diferencia.TotalDays != 1 ? "s" : "")}";

            if (diferencia.TotalDays < 30)
                return $"Hace {(int)(diferencia.TotalDays / 7)} semana{((int)(diferencia.TotalDays / 7) != 1 ? "s" : "")}";

            return FormatearFecha(fecha);
        }

        /// <summary>
        /// Verifica si una fecha es hoy
        /// </summary>
        /// <param name="fecha">Fecha a verificar</param>
        /// <returns>True si es hoy, False en caso contrario</returns>
        public static bool EsHoy(DateTime fecha)
        {
            return fecha.Date == DateTime.Today;
        }

        /// <summary>
        /// Verifica si una fecha es ayer
        /// </summary>
        /// <param name="fecha">Fecha a verificar</param>
        /// <returns>True si es ayer, False en caso contrario</returns>
        public static bool EsAyer(DateTime fecha)
        {
            return fecha.Date == DateTime.Today.AddDays(-1);
        }

        /// <summary>
        /// Verifica si una fecha cae en domingo
        /// </summary>
        /// <param name="fecha">Fecha a verificar</param>
        /// <returns>True si es domingo, False en caso contrario</returns>
        public static bool EsDomingo(DateTime fecha)
        {
            return fecha.DayOfWeek == DayOfWeek.Sunday;
        }
    }
}
