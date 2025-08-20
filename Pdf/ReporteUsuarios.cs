using System;
using System.IO;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using RegistroUsuarios.Data;

namespace RegistroUsuarios.Pdf
{
    public static class ReporteUsuarios
    {
        public static void Generar()
        {
            var repo = new UsuarioRepository();
            var usuarios = repo.GetAll().ToList();
            var fecha = DateTime.Now;
            var nombreArchivo = Path.Combine(AppContext.BaseDirectory, $"ReporteUsuarios_{fecha:yyyyMMdd_HHmm}.pdf");

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);
                    page.Header().Text($"Reporte de Usuarios - {fecha:dd/MM/yyyy HH:mm}").FontSize(18).SemiBold();
                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2); // Nombre
                            columns.RelativeColumn();   // Nº Registro
                            columns.RelativeColumn();   // DNI/NIE
                            columns.RelativeColumn();   // Edad
                            columns.RelativeColumn(2);  // Correo
                            columns.RelativeColumn();   // Teléfono
                        });

                        // Encabezados
                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Text("Nombre");
                            header.Cell().Element(CellStyle).Text("Nº Registro");
                            header.Cell().Element(CellStyle).Text("DNI/NIE");
                            header.Cell().Element(CellStyle).Text("Edad");
                            header.Cell().Element(CellStyle).Text("Correo");
                            header.Cell().Element(CellStyle).Text("Teléfono");

                            static IContainer CellStyle(IContainer c) => c.DefaultTextStyle(x => x.SemiBold()).Padding(2).Background(Colors.Grey.Lighten3);
                        });

                        foreach (var u in usuarios)
                        {
                            table.Cell().Element(c => c.Padding(2)).Text(u.Nombre);
                            table.Cell().Element(c => c.Padding(2)).Text(u.NumeroRegistro);
                            table.Cell().Element(c => c.Padding(2)).Text(u.Documento ?? "-");
                            table.Cell().Element(c => c.Padding(2)).Text(u.Edad?.ToString() ?? "-");
                            table.Cell().Element(c => c.Padding(2)).Text(u.Correo ?? "-");
                            table.Cell().Element(c => c.Padding(2)).Text(u.Telefono ?? "-");
                        }
                    });
                    page.Footer().AlignRight().Text(text => { text.Span("Página "); text.CurrentPageNumber(); text.Span(" de "); text.TotalPages(); });
                });
            })
            .GeneratePdf(nombreArchivo);

            System.Windows.Forms.MessageBox.Show($"PDF generado:\n{nombreArchivo}", "PDF", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Information);
        }
    }
}
