using MaterialSkin.Controls;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Reports
{
    public partial class Reporte
    {
        private void AutoSizeAndFill(MaterialListView lv)
        {
            if (lv.Columns.Count == 0) return;

            // Autoajustar todas menos la última al contenido
            for (int i = 0; i < lv.Columns.Count - 1; i++)
                lv.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.ColumnContent);

            // Asegurar ancho mínimo por encabezado
            for (int i = 0; i < lv.Columns.Count - 1; i++)
            {
                int headerWidth = TextRenderer.MeasureText(lv.Columns[i].Text, lv.Font).Width + 24;
                if (lv.Columns[i].Width < headerWidth) lv.Columns[i].Width = headerWidth;
            }

            // Última columna rellena espacio restante
            int sum = 0;
            for (int i = 0; i < lv.Columns.Count - 1; i++) sum += lv.Columns[i].Width;

            int scrollbarMargin = SystemInformation.VerticalScrollBarWidth;
            int remaining = lv.ClientSize.Width - sum - scrollbarMargin;
            var last = lv.Columns[lv.Columns.Count - 1];

            int lastHeader = TextRenderer.MeasureText(last.Text, lv.Font).Width + 24;
            last.Width = Math.Max(remaining, lastHeader);
        }

        private void LlenarListView<T>(IEnumerable<T> data)
        {
            materialListView1.BeginUpdate();
            materialListView1.Items.Clear();
            materialListView1.Columns.Clear();

            var list = data?.ToList() ?? new List<T>();
            if (list.Count == 0)
            {
                materialListView1.EndUpdate();
                return;
            }

            // Propiedades (columnas) desde el tipo T
            var props = typeof(T).GetProperties();

            // Crear columnas
            foreach (var p in props)
                materialListView1.Columns.Add(p.Name, 100, System.Windows.Forms.HorizontalAlignment.Left);

            // Agregar filas
            foreach (var item in list)
            {
                var values = props.Select(p =>
                {
                    var val = p.GetValue(item);
                    return val == null ? "" : (val is DateTime dt ? dt.ToString("yyyy-MM-dd HH:mm") : val.ToString());
                }).ToArray();

                materialListView1.Items.Add(new ListViewItem(values));
            }

            // Ajuste final
            AutoSizeAndFill(materialListView1);
            materialListView1.EndUpdate();
        }

        private void ExportListViewToPdf_QuestPDF(MaterialListView lv, string path, string titulo)
        {
            if (lv.Columns.Count == 0 || lv.Items.Count == 0)
                throw new InvalidOperationException("No hay datos para exportar.");

            // Licencia Community
            QuestPDF.Settings.License = LicenseType.Community;

            // Encabezados y filas
            var headers = lv.Columns.Cast<ColumnHeader>().Select(c => c.Text ?? "").ToList();
            var rows = lv.Items.Cast<ListViewItem>()
                               .Select(it => it.SubItems.Cast<ListViewItem.ListViewSubItem>()
                                                        .Select(s => s.Text ?? "").ToList())
                               .ToList();

            // Pesos relativos (no porcentajes) basados en ancho visible del ListView
            var colWidths = lv.Columns.Cast<ColumnHeader>().Select(c => Math.Max(c.Width, 60)).ToList();
            float sum = colWidths.Sum();
            var weights = colWidths.Select(w => Math.Max(1f, w / sum * headers.Count)).ToList();
            // ↑ Garantizamos mínimo 1 para que ninguna columna quede con peso 0

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(20);
                    page.DefaultTextStyle(x => x.FontSize(9));
                    page.Background(Colors.Grey.Lighten4);

                    // Encabezado
                    page.Header().Column(col =>
                    {
                        col.Spacing(4);
                        col.Item().Text(titulo).SemiBold().FontSize(14);
                        col.Item().Text($"Generado: {DateTime.Now:dd/MM/yyyy HH:mm}")
                                  .FontSize(9).FontColor(Colors.Grey.Darken2);
                    });

                    // Tabla
                    page.Content().Table(table =>
                    {
                        // Definir TODAS las columnas en una sola llamada
                        table.ColumnsDefinition(columns =>
                        {
                            for (int i = 0; i < headers.Count; i++)
                                columns.RelativeColumn(weights[i]);
                        });

                        // Header
                        table.Header(header =>
                        {
                            for (int i = 0; i < headers.Count; i++)
                            {
                                header.Cell()
                                      .Background(Colors.Grey.Darken2)
                                      .Padding(6)
                                      .Text(headers[i])
                                      .FontColor(Colors.White)
                                      .SemiBold();
                            }
                        });

                        // Filas (cebra)
                        bool odd = false;
                        foreach (var r in rows)
                        {
                            odd = !odd;
                            for (int c = 0; c < headers.Count; c++)
                            {
                                var txt = c < r.Count ? r[c] : "";
                                table.Cell()
                                     .Background(odd ? Colors.Grey.Lighten3 : Colors.White)
                                     .BorderBottom(1).BorderColor(Colors.Grey.Lighten1)
                                     .Padding(5)
                                     .Text(txt);
                            }
                        }
                    });

                    // Pie de página
                    page.Footer()
                        .AlignRight()
                        .Text(x =>
                        {
                            x.Span("Página ");
                            x.CurrentPageNumber();
                            x.Span(" de ");
                            x.TotalPages();
                        });
                });
            })
            .GeneratePdf(path);
        }
    }
}
