using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using POSBusSuray.Visualizador.Models;
using POSBusSuray.Visualizador.Helpers;
using Serilog;

namespace POSBusSuray.Visualizador.Services
{
    /// <summary>
    /// Servicio para exportación de datos a Excel y PDF
    /// </summary>
    public class ExportService
    {
        private readonly ILogger _logger;
        private readonly string _exportPath;

        /// <summary>
        /// Constructor del servicio de exportación
        /// </summary>
        /// <param name="exportSettings">Configuración de exportación</param>
        public ExportService(ExportSettings exportSettings)
        {
            _logger = Log.ForContext<ExportService>();
            _exportPath = exportSettings.DefaultExportPath;

            // Crear directorio de exportación si no existe
            if (!Directory.Exists(_exportPath))
            {
                Directory.CreateDirectory(_exportPath);
                _logger.Information($"Directorio de exportación creado: {_exportPath}");
            }

            // Configurar licencia de QuestPDF (Community)
            QuestPDF.Settings.License = LicenseType.Community;
        }

        #region Exportación a Excel

        /// <summary>
        /// Exporta una lista de cierres a Excel
        /// </summary>
        /// <param name="cierres">Lista de cierres a exportar</param>
        /// <returns>Ruta del archivo generado</returns>
        public string ExportarCierresAExcel(List<CierreCaja> cierres)
        {
            try
            {
                string fileName = $"Cierres_Caja_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                string fullPath = Path.Combine(_exportPath, fileName);

                using var workbook = new XLWorkbook();

                // Hoja de resumen
                var worksheetResumen = workbook.Worksheets.Add("Resumen");
                CrearHojaResumenCierres(worksheetResumen, cierres);

                // Hoja de detalle
                var worksheetDetalle = workbook.Worksheets.Add("Detalle de Cierres");
                CrearHojaDetalleCierres(worksheetDetalle, cierres);

                workbook.SaveAs(fullPath);

                _logger.Information($"Excel generado exitosamente: {fullPath}");
                return fullPath;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al exportar cierres a Excel");
                throw;
            }
        }

        /// <summary>
        /// Exporta un cierre individual con sus transacciones a Excel
        /// </summary>
        /// <param name="cierre">Cierre a exportar</param>
        /// <param name="transacciones">Lista de transacciones del cierre</param>
        /// <param name="desglose">Desglose por tipo de pasaje</param>
        /// <returns>Ruta del archivo generado</returns>
        public string ExportarCierreDetalladoAExcel(CierreCaja cierre, List<Transaccion> transacciones, List<DesglosePasaje> desglose)
        {
            try
            {
                string fileName = $"Cierre_{cierre.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
                string fullPath = Path.Combine(_exportPath, fileName);

                using var workbook = new XLWorkbook();

                // Hoja 1: Información del cierre
                var worksheetInfo = workbook.Worksheets.Add("Información del Cierre");
                CrearHojaInformacionCierre(worksheetInfo, cierre, desglose);

                // Hoja 2: Transacciones
                var worksheetTransacciones = workbook.Worksheets.Add("Transacciones");
                CrearHojaTransacciones(worksheetTransacciones, transacciones);

                // Hoja 3: Desglose
                var worksheetDesglose = workbook.Worksheets.Add("Desglose por Pasaje");
                CrearHojaDesglose(worksheetDesglose, desglose);

                workbook.SaveAs(fullPath);

                _logger.Information($"Excel detallado generado exitosamente: {fullPath}");
                return fullPath;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error al exportar cierre {cierre.Id} a Excel");
                throw;
            }
        }

        private void CrearHojaResumenCierres(IXLWorksheet worksheet, List<CierreCaja> cierres)
        {
            // Título
            worksheet.Cell(1, 1).Value = "RESUMEN DE CIERRES DE CAJA";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 16;
            worksheet.Range(1, 1, 1, 4).Merge();

            // Fecha de generación
            worksheet.Cell(2, 1).Value = $"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm:ss}";
            worksheet.Range(2, 1, 2, 4).Merge();

            // Estadísticas generales
            worksheet.Cell(4, 1).Value = "Total de Cierres:";
            worksheet.Cell(4, 2).Value = cierres.Count;
            worksheet.Cell(4, 2).Style.Font.Bold = true;

            worksheet.Cell(5, 1).Value = "Total Ingresos:";
            worksheet.Cell(5, 2).Value = CurrencyHelper.FormatearPesosChilenos(cierres.Sum(c => c.TotalIngresos));
            worksheet.Cell(5, 2).Style.Font.Bold = true;

            worksheet.Cell(6, 1).Value = "Total Transacciones:";
            worksheet.Cell(6, 2).Value = cierres.Sum(c => c.TotalTransacciones);
            worksheet.Cell(6, 2).Style.Font.Bold = true;

            // Espacio
            int row = 8;

            // Encabezados de tabla
            worksheet.Cell(row, 1).Value = "ID";
            worksheet.Cell(row, 2).Value = "Fecha de Cierre";
            worksheet.Cell(row, 3).Value = "Total Ingresos";
            worksheet.Cell(row, 4).Value = "Transacciones";
            worksheet.Cell(row, 5).Value = "Dispositivo";
            worksheet.Cell(row, 6).Value = "Sincronizado el";

            var headerRange = worksheet.Range(row, 1, row, 6);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
            headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

            row++;

            // Datos
            foreach (var cierre in cierres)
            {
                worksheet.Cell(row, 1).Value = cierre.Id;
                worksheet.Cell(row, 2).Value = cierre.FechaCierreFormateada;
                worksheet.Cell(row, 3).Value = CurrencyHelper.FormatearPesosChilenos(cierre.TotalIngresos);
                worksheet.Cell(row, 4).Value = cierre.TotalTransacciones;
                worksheet.Cell(row, 5).Value = cierre.DispositivoOrigen;
                worksheet.Cell(row, 6).Value = cierre.SincronizadoEn.ToString("dd/MM/yyyy HH:mm:ss");

                row++;
            }

            // Formato
            worksheet.Columns().AdjustToContents();
        }

        private void CrearHojaDetalleCierres(IXLWorksheet worksheet, List<CierreCaja> cierres)
        {
            // Encabezados
            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "Fecha de Cierre";
            worksheet.Cell(1, 3).Value = "Total Ingresos";
            worksheet.Cell(1, 4).Value = "Total Transacciones";
            worksheet.Cell(1, 5).Value = "Promedio por Transacción";
            worksheet.Cell(1, 6).Value = "Dispositivo Origen";
            worksheet.Cell(1, 7).Value = "PDF Path";
            worksheet.Cell(1, 8).Value = "Sincronizado el";

            var headerRange = worksheet.Range(1, 1, 1, 8);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.DarkBlue;
            headerRange.Style.Font.FontColor = XLColor.White;

            int row = 2;
            foreach (var cierre in cierres)
            {
                worksheet.Cell(row, 1).Value = cierre.Id;
                worksheet.Cell(row, 2).Value = cierre.FechaCierreFormateada;
                worksheet.Cell(row, 3).Value = CurrencyHelper.FormatearPesosChilenos(cierre.TotalIngresos);
                worksheet.Cell(row, 4).Value = cierre.TotalTransacciones;
                worksheet.Cell(row, 5).Value = CurrencyHelper.FormatearPesosChilenos(cierre.PromedioTransaccion);
                worksheet.Cell(row, 6).Value = cierre.DispositivoOrigen;
                worksheet.Cell(row, 7).Value = cierre.PdfPath ?? "N/A";
                worksheet.Cell(row, 8).Value = cierre.SincronizadoEn.ToString("dd/MM/yyyy HH:mm:ss");

                row++;
            }

            worksheet.Columns().AdjustToContents();
        }

        private void CrearHojaInformacionCierre(IXLWorksheet worksheet, CierreCaja cierre, List<DesglosePasaje> desglose)
        {
            // Título
            worksheet.Cell(1, 1).Value = $"CIERRE DE CAJA #{cierre.Id}";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 18;
            worksheet.Range(1, 1, 1, 2).Merge();

            int row = 3;

            // Información del cierre
            worksheet.Cell(row, 1).Value = "Fecha de Cierre:";
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Cell(row, 2).Value = cierre.FechaCierreFormateada;
            row++;

            worksheet.Cell(row, 1).Value = "Dispositivo:";
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Cell(row, 2).Value = cierre.DispositivoOrigen;
            row++;

            worksheet.Cell(row, 1).Value = "Sincronizado el:";
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Cell(row, 2).Value = cierre.SincronizadoEn.ToString("dd/MM/yyyy HH:mm:ss");
            row += 2;

            // Totales destacados
            worksheet.Cell(row, 1).Value = "TOTAL INGRESOS:";
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Cell(row, 1).Style.Font.FontSize = 14;
            worksheet.Cell(row, 2).Value = CurrencyHelper.FormatearPesosChilenos(cierre.TotalIngresos);
            worksheet.Cell(row, 2).Style.Font.FontSize = 14;
            worksheet.Cell(row, 2).Style.Font.Bold = true;
            worksheet.Cell(row, 2).Style.Fill.BackgroundColor = XLColor.LightGreen;
            row++;

            worksheet.Cell(row, 1).Value = "Total Transacciones:";
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Cell(row, 2).Value = cierre.TotalTransacciones;
            row++;

            worksheet.Cell(row, 1).Value = "Promedio por Transacción:";
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Cell(row, 2).Value = CurrencyHelper.FormatearPesosChilenos(cierre.PromedioTransaccion);
            row += 2;

            // Desglose por tipo de pasaje
            worksheet.Cell(row, 1).Value = "DESGLOSE POR TIPO DE PASAJE";
            worksheet.Cell(row, 1).Style.Font.Bold = true;
            worksheet.Cell(row, 1).Style.Font.FontSize = 12;
            row++;

            worksheet.Cell(row, 1).Value = "Tipo de Pasaje";
            worksheet.Cell(row, 2).Value = "Cantidad";
            worksheet.Cell(row, 3).Value = "Tarifa Unitaria";
            worksheet.Cell(row, 4).Value = "Subtotal";
            worksheet.Cell(row, 5).Value = "Porcentaje";

            var headerRange = worksheet.Range(row, 1, row, 5);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
            row++;

            foreach (var item in desglose)
            {
                worksheet.Cell(row, 1).Value = item.TipoPasaje;
                worksheet.Cell(row, 2).Value = item.Cantidad;
                worksheet.Cell(row, 3).Value = CurrencyHelper.FormatearPesosChilenos(item.TarifaUnitaria);
                worksheet.Cell(row, 4).Value = CurrencyHelper.FormatearPesosChilenos(item.Subtotal);
                worksheet.Cell(row, 5).Value = $"{item.Porcentaje:F1}%";
                row++;
            }

            worksheet.Columns().AdjustToContents();
        }

        private void CrearHojaTransacciones(IXLWorksheet worksheet, List<Transaccion> transacciones)
        {
            // Encabezados
            worksheet.Cell(1, 1).Value = "ID";
            worksheet.Cell(1, 2).Value = "Fecha";
            worksheet.Cell(1, 3).Value = "Hora";
            worksheet.Cell(1, 4).Value = "Tipo de Pasaje";
            worksheet.Cell(1, 5).Value = "Valor";
            worksheet.Cell(1, 6).Value = "Comprobante";
            worksheet.Cell(1, 7).Value = "Dispositivo";

            var headerRange = worksheet.Range(1, 1, 1, 7);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.DarkBlue;
            headerRange.Style.Font.FontColor = XLColor.White;

            int row = 2;
            foreach (var trans in transacciones)
            {
                worksheet.Cell(row, 1).Value = trans.Id;
                worksheet.Cell(row, 2).Value = trans.FechaFormateada;
                worksheet.Cell(row, 3).Value = trans.Hora;
                worksheet.Cell(row, 4).Value = trans.NombrePasaje;
                worksheet.Cell(row, 5).Value = CurrencyHelper.FormatearPesosChilenos(trans.Valor);
                worksheet.Cell(row, 6).Value = trans.Comprobante;
                worksheet.Cell(row, 7).Value = trans.DispositivoOrigen;
                row++;
            }

            // Total al final
            worksheet.Cell(row, 4).Value = "TOTAL:";
            worksheet.Cell(row, 4).Style.Font.Bold = true;
            worksheet.Cell(row, 5).Value = CurrencyHelper.FormatearPesosChilenos(transacciones.Sum(t => t.Valor));
            worksheet.Cell(row, 5).Style.Font.Bold = true;
            worksheet.Cell(row, 5).Style.Fill.BackgroundColor = XLColor.Yellow;

            worksheet.Columns().AdjustToContents();
        }

        private void CrearHojaDesglose(IXLWorksheet worksheet, List<DesglosePasaje> desglose)
        {
            // Título
            worksheet.Cell(1, 1).Value = "DESGLOSE POR TIPO DE PASAJE";
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 14;
            worksheet.Range(1, 1, 1, 5).Merge();

            // Encabezados
            worksheet.Cell(3, 1).Value = "Tipo de Pasaje";
            worksheet.Cell(3, 2).Value = "Cantidad Vendida";
            worksheet.Cell(3, 3).Value = "Tarifa Unitaria";
            worksheet.Cell(3, 4).Value = "Subtotal";
            worksheet.Cell(3, 5).Value = "Porcentaje";

            var headerRange = worksheet.Range(3, 1, 3, 5);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.Orange;
            headerRange.Style.Font.FontColor = XLColor.White;

            int row = 4;
            foreach (var item in desglose)
            {
                worksheet.Cell(row, 1).Value = item.TipoPasaje;
                worksheet.Cell(row, 2).Value = item.Cantidad;
                worksheet.Cell(row, 3).Value = CurrencyHelper.FormatearPesosChilenos(item.TarifaUnitaria);
                worksheet.Cell(row, 4).Value = CurrencyHelper.FormatearPesosChilenos(item.Subtotal);
                worksheet.Cell(row, 5).Value = $"{item.Porcentaje:F2}%";
                row++;
            }

            // Total
            row++;
            worksheet.Cell(row, 3).Value = "TOTAL:";
            worksheet.Cell(row, 3).Style.Font.Bold = true;
            worksheet.Cell(row, 4).Value = CurrencyHelper.FormatearPesosChilenos(desglose.Sum(d => d.Subtotal));
            worksheet.Cell(row, 4).Style.Font.Bold = true;
            worksheet.Cell(row, 4).Style.Fill.BackgroundColor = XLColor.LightGreen;
            worksheet.Cell(row, 5).Value = "100.00%";

            worksheet.Columns().AdjustToContents();
        }

        #endregion

        #region Exportación a PDF

        /// <summary>
        /// Exporta un cierre con sus transacciones a PDF
        /// </summary>
        /// <param name="cierre">Cierre a exportar</param>
        /// <param name="transacciones">Lista de transacciones del cierre</param>
        /// <param name="desglose">Desglose por tipo de pasaje</param>
        /// <returns>Ruta del archivo generado</returns>
        public string ExportarCierreAPDF(CierreCaja cierre, List<Transaccion> transacciones, List<DesglosePasaje> desglose)
        {
            try
            {
                string fileName = $"Cierre_{cierre.Id}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                string fullPath = Path.Combine(_exportPath, fileName);

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.Letter);
                        page.Margin(2, Unit.Centimetre);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header()
                            .Text($"POSBUS SURAY - Cierre de Caja #{cierre.Id}")
                            .SemiBold().FontSize(18).FontColor(Colors.Blue.Darken2);

                        page.Content()
                            .PaddingVertical(1, Unit.Centimetre)
                            .Column(col =>
                            {
                                // Información del cierre
                                col.Item().Element(container => CrearSeccionInformacionPDF(container, cierre));

                                col.Item().PaddingTop(15).Element(container => CrearSeccionDesglosePDF(container, desglose));

                                col.Item().PaddingTop(15).Element(container => CrearSeccionTransaccionesPDF(container, transacciones));
                            });

                        page.Footer()
                            .AlignCenter()
                            .Text(text =>
                            {
                                text.Span($"Generado el {DateTime.Now:dd/MM/yyyy HH:mm:ss} | ");
                                text.Span("Página ");
                                text.CurrentPageNumber();
                                text.Span(" de ");
                                text.TotalPages();
                            })
                            .FontSize(8);
                    });
                })
                .GeneratePdf(fullPath);

                _logger.Information($"PDF generado exitosamente: {fullPath}");
                return fullPath;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, $"Error al exportar cierre {cierre.Id} a PDF");
                throw;
            }
        }

        private void CrearSeccionInformacionPDF(IContainer container, CierreCaja cierre)
        {
            container.Background(Colors.Grey.Lighten3).Padding(10).Column(col =>
            {
                col.Item().Text("INFORMACIÓN DEL CIERRE").Bold().FontSize(12);
                col.Item().PaddingTop(5).Row(row =>
                {
                    row.RelativeItem().Column(column =>
                    {
                        column.Item().Text($"Fecha de Cierre: {cierre.FechaCierreFormateada}");
                        column.Item().Text($"Dispositivo: {cierre.DispositivoOrigen}");
                        column.Item().Text($"Sincronizado: {cierre.SincronizadoEn:dd/MM/yyyy HH:mm:ss}");
                    });
                    row.RelativeItem().Column(column =>
                    {
                        column.Item().Text($"Total Ingresos: {CurrencyHelper.FormatearPesosChilenos(cierre.TotalIngresos)}")
                            .Bold().FontSize(14).FontColor(Colors.Green.Darken2);
                        column.Item().Text($"Total Transacciones: {cierre.TotalTransacciones}");
                        column.Item().Text($"Promedio: {CurrencyHelper.FormatearPesosChilenos(cierre.PromedioTransaccion)}");
                    });
                });
            });
        }

        private void CrearSeccionDesglosePDF(IContainer container, List<DesglosePasaje> desglose)
        {
            container.Column(col =>
            {
                col.Item().Text("DESGLOSE POR TIPO DE PASAJE").Bold().FontSize(11);

                col.Item().PaddingTop(5).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(1);
                    });

                    // Encabezados
                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Blue.Medium).Padding(5)
                            .Text("Tipo de Pasaje").FontColor(Colors.White).Bold();
                        header.Cell().Background(Colors.Blue.Medium).Padding(5)
                            .Text("Cant.").FontColor(Colors.White).Bold();
                        header.Cell().Background(Colors.Blue.Medium).Padding(5)
                            .Text("Tarifa Unit.").FontColor(Colors.White).Bold();
                        header.Cell().Background(Colors.Blue.Medium).Padding(5)
                            .Text("Subtotal").FontColor(Colors.White).Bold();
                        header.Cell().Background(Colors.Blue.Medium).Padding(5)
                            .Text("%").FontColor(Colors.White).Bold();
                    });

                    // Datos
                    foreach (var item in desglose)
                    {
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                            .Text(item.TipoPasaje);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                            .Text(item.Cantidad.ToString()).AlignCenter();
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                            .Text(CurrencyHelper.FormatearPesosChilenos(item.TarifaUnitaria));
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                            .Text(CurrencyHelper.FormatearPesosChilenos(item.Subtotal)).Bold();
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5)
                            .Text($"{item.Porcentaje:F1}%").AlignCenter();
                    }
                });
            });
        }

        private void CrearSeccionTransaccionesPDF(IContainer container, List<Transaccion> transacciones)
        {
            container.Column(col =>
            {
                col.Item().Text($"TRANSACCIONES ({transacciones.Count} registros)").Bold().FontSize(11);

                col.Item().PaddingTop(5).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                    });

                    // Encabezados
                    table.Header(header =>
                    {
                        header.Cell().Background(Colors.Orange.Medium).Padding(5)
                            .Text("Fecha").FontColor(Colors.White).Bold().FontSize(8);
                        header.Cell().Background(Colors.Orange.Medium).Padding(5)
                            .Text("Hora").FontColor(Colors.White).Bold().FontSize(8);
                        header.Cell().Background(Colors.Orange.Medium).Padding(5)
                            .Text("Tipo de Pasaje").FontColor(Colors.White).Bold().FontSize(8);
                        header.Cell().Background(Colors.Orange.Medium).Padding(5)
                            .Text("Valor").FontColor(Colors.White).Bold().FontSize(8);
                        header.Cell().Background(Colors.Orange.Medium).Padding(5)
                            .Text("Comprobante").FontColor(Colors.White).Bold().FontSize(8);
                    });

                    // Datos (limitar a 50 para que quepa en PDF)
                    int count = 0;
                    foreach (var trans in transacciones.Take(50))
                    {
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(3)
                            .Text(trans.FechaFormateada).FontSize(8);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(3)
                            .Text(trans.Hora).FontSize(8);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(3)
                            .Text(trans.NombrePasaje).FontSize(8);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(3)
                            .Text(CurrencyHelper.FormatearPesosChilenos(trans.Valor)).FontSize(8);
                        table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(3)
                            .Text(trans.Comprobante).FontSize(8);
                        count++;
                    }

                    if (transacciones.Count > 50)
                    {
                        table.Cell().ColumnSpan(5).Padding(5)
                            .Text($"... y {transacciones.Count - 50} transacciones más")
                            .FontSize(8).Italic();
                    }
                });
            });
        }

        #endregion
    }
}
