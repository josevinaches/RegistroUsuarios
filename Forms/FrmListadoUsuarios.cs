using ExcelDataReader;
using RegistroUsuarios.Data;
using RegistroUsuarios.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using RegistroUsuarios.Utils;
namespace RegistroUsuarios.Forms
{
    public class FrmListadoUsuarios : Form
    {
        // Controles
        private readonly TextBox txtBuscar = new ();
        private readonly Button btnEditar = new () { Text = "Editar" };
        private readonly Button btnEliminar = new () { Text = "Eliminar" };
        private readonly DataGridView grid = new ()

        {
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            Dock = DockStyle.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false
        };

        // Datos en memoria para filtrar sin consultar la BD cada vez
        private BindingList<Usuario> data = [];
        private List<Usuario> all = [];
        private readonly Button btnImportar = new() { Text = "Importar Excel" };
        public FrmListadoUsuarios()
        {
            Text = "Listado de usuarios";
            Width = 900;
            Height = 500;
            StartPosition = FormStartPosition.CenterParent;

            // Panel superior
            var panelTop = new FlowLayoutPanel()
            {
                Dock = DockStyle.Top,
                Height = 44,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(10, 8, 10, 8),
                WrapContents = false
            };
            var lblBuscar = new Label() { Text = "Buscar:", AutoSize = true, Padding = new Padding(0, 8, 6, 0) };
            txtBuscar.Width = 300;
            txtBuscar.Height = 100;
            // Botón importar Excel con tamaño fijo
            btnImportar.Width = 150;
            btnImportar.Height = 28;
           // btnImportar.Margin = new Padding(15, 5, 0, 5); // separador para que se vea
           btnEditar.Width = 75;
            btnEliminar.Width = 75;
            btnEditar.Height = 28;
            btnEliminar.Height = 28;
            // Añadir en orden
            panelTop.Controls.Add(lblBuscar);
            panelTop.Controls.Add(txtBuscar);
            panelTop.Controls.Add(btnEditar);
            panelTop.Controls.Add(btnEliminar);
            panelTop.Controls.Add(btnImportar);
            Controls.Add(grid);
            Controls.Add(panelTop);
            // Eventos
            grid.CellDoubleClick += (s, e) => EditarSeleccionado();
            btnEditar.Click += (s, e) => EditarSeleccionado();
            btnEliminar.Click += (s, e) => EliminarSeleccionado();
            txtBuscar.TextChanged += (s, e) => AplicarFiltro();
            btnImportar.Click += (s, e) => ImportarExcel();
            

            // Carga inicial
            Load += (s, e) => Recargar();
        }

        // ====== Núcleo ======

        // ====== Importador ======
        private void ImportarExcel()
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Selecciona Excel o CSV",
                Filter = "Excel (*.xlsx;*.xls)|*.xlsx;*.xls|CSV (*.csv)|*.csv",
                Multiselect = false
            };
            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            var ruta = ofd.FileName;
            var repo = new UsuarioRepository();

            var rechazados = new List<Rechazado>();

            int creados = 0, duplicados = 0, vacios = 0, errores = 0,
                emailsInvalidos = 0, documentosInvalidos = 0;

            try
            {
                List<Usuario> filas = ruta.EndsWith(".csv", StringComparison.OrdinalIgnoreCase)
                    ? LeerCsv(ruta)
                    : LeerExcel(ruta);

                foreach (var u in filas)
                {
                    // Validación mínima
                    if (string.IsNullOrWhiteSpace(u.NumeroRegistro) || string.IsNullOrWhiteSpace(u.Nombre))
                    {
                        vacios++;
                        rechazados.Add(new Rechazado
                        {
                            NumeroRegistro = u.NumeroRegistro,
                            Nombre = u.Nombre,
                            Telefono = u.Telefono,
                            Correo = u.Correo,
                            Documento = u.Documento,
                            Motivo = "Campos obligatorios vacíos (NumeroRegistro/Nombre)"
                        });
                        continue;
                    }

                    // Duplicado por Nº Registro
                    if (repo.ExistsNumeroRegistro(u.NumeroRegistro.Trim()))
                    {
                        duplicados++;
                        rechazados.Add(new Rechazado
                        {
                            NumeroRegistro = u.NumeroRegistro,
                            Nombre = u.Nombre,
                            Telefono = u.Telefono,
                            Correo = u.Correo,
                            Documento = u.Documento,
                            Motivo = "Duplicado (NumeroRegistro ya existe)"
                        });
                        continue;
                    }

                    // Normalizar
                    u.NumeroRegistro = u.NumeroRegistro.Trim();
                    u.Nombre = u.Nombre.Trim();
                    u.CreatedAt = DateTime.Now;

                    // Correo: normaliza y valida (si viene informado)
                    if (!string.IsNullOrWhiteSpace(u.Correo))
                    {
                        u.Correo = EmailHelper.Normalizar(u.Correo);
                        if (!EmailHelper.EsValido(u.Correo))
                        {
                            emailsInvalidos++;
                            rechazados.Add(new Rechazado
                            {
                                NumeroRegistro = u.NumeroRegistro,
                                Nombre = u.Nombre,
                                Telefono = u.Telefono,
                                Correo = u.Correo,
                                Documento = u.Documento,
                                Motivo = "Correo inválido"
                            });
                            continue;
                        }
                    }

                    // Documento: completar letra o descartar
                    if (!string.IsNullOrWhiteSpace(u.Documento))
                    {
                        var docOk = DocumentoHelper.ForzarConLetra(u.Documento);
                        if (docOk is null)
                        {
                            documentosInvalidos++;
                            rechazados.Add(new Rechazado
                            {
                                NumeroRegistro = u.NumeroRegistro,
                                Nombre = u.Nombre,
                                Telefono = u.Telefono,
                                Correo = u.Correo,
                                Documento = u.Documento,
                                Motivo = "DNI/NIE inválido (falta o letra incorrecta)"
                            });
                            continue; // no entra
                        }
                        u.Documento = docOk;
                    }

                    try { repo.Add(u); creados++; }
                    catch
                    {
                        errores++;
                        rechazados.Add(new Rechazado
                        {
                            NumeroRegistro = u.NumeroRegistro,
                            Nombre = u.Nombre,
                            Telefono = u.Telefono,
                            Correo = u.Correo,
                            Documento = u.Documento,
                            Motivo = "Error al insertar en BD"
                        });
                    }
                }

                // Exportar rechazados si hay
                string? pathRech = null;
                if (rechazados.Count > 0)
                    pathRech = ExportarRechazadosExcel(rechazados);

                MessageBox.Show(
                    $"Importación finalizada.\n" +
                    $"✔️ Importados: {creados}\n" +
                    $"❌ No importados: {duplicados + vacios + errores + emailsInvalidos + documentosInvalidos}\n\n" +
                    $"- Duplicados: {duplicados}\n" +
                    $"- Vacíos: {vacios}\n" +
                    $"- Emails inválidos: {emailsInvalidos}\n" +
                    $"- Documentos inválidos: {documentosInvalidos}\n" +
                    $"- Otros errores: {errores}\n\n" +
                    (pathRech != null ? $"Se guardó el Excel de rechazados en:\n{pathRech}" : ""),
                    "Importar Excel/CSV",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Recargar(); // refresca la grilla
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error importando: " + ex.Message, "Importar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private static string ExportarRechazadosExcel(List<Rechazado> rechazados)
        {
            var carpeta = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            var nombre = $"Usuarios_Rechazados_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            var ruta = System.IO.Path.Combine(carpeta, nombre);

            using var wb = new ClosedXML.Excel.XLWorkbook();
            var ws = wb.Worksheets.Add("Rechazados");

            // Cabeceras
            ws.Cell(1, 1).Value = "NumeroRegistro";
            ws.Cell(1, 2).Value = "Nombre";
            ws.Cell(1, 3).Value = "Telefono";
            ws.Cell(1, 4).Value = "Correo";
            ws.Cell(1, 5).Value = "Documento";
            ws.Cell(1, 6).Value = "Motivo";

            // Datos
            int row = 2;
            foreach (var r in rechazados)
            {
                ws.Cell(row, 1).Value = r.NumeroRegistro ?? "";
                ws.Cell(row, 2).Value = r.Nombre ?? "";
                ws.Cell(row, 3).Value = r.Telefono ?? "";
                ws.Cell(row, 4).Value = r.Correo ?? "";
                ws.Cell(row, 5).Value = r.Documento ?? "";
                ws.Cell(row, 6).Value = r.Motivo;
                row++;
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(ruta);
            return ruta;
        }



        // ===== Lectores =====
        private static List<RegistroUsuarios.Models.Usuario> LeerExcel(string path)
        {
            var list = new List<RegistroUsuarios.Models.Usuario>();
            using var fs = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = ExcelDataReader.ExcelReaderFactory.CreateReader(fs);
            var ds = reader.AsDataSet(new ExcelDataReader.ExcelDataSetConfiguration
            {
                ConfigureDataTable = _ => new ExcelDataReader.ExcelDataTableConfiguration { UseHeaderRow = true }
            });

            var dt = ds.Tables[0];

            // función NO estática (puede usar dt) — Opción A
            string? Get(System.Data.DataRow r, string col)
                => dt.Columns.Contains(col) ? r[col]?.ToString() : null;

            foreach (System.Data.DataRow row in dt.Rows)
            {
                list.Add(MapRow(
                    Get(row, "NumeroRegistro"),
                    Get(row, "Nombre"),
                    Get(row, "Telefono"),
                    Get(row, "Correo"),
                    Get(row, "Documento"),
                    Get(row, "FechaNacimiento"),
                    Get(row, "Edad")
                ));
            }
            return list;
        }


        private static List<RegistroUsuarios.Models.Usuario> LeerCsv(string path)
        {
            var list = new List<RegistroUsuarios.Models.Usuario>();
            var lines = File.ReadAllLines(path);
            if (lines.Length == 0) return list;

            // Detecta separador (coma o punto y coma)
            char sep = lines[0].Contains(';') ? ';' : ',';

            var headers = lines[0].Split(sep);
            int idx(string name) => Array.FindIndex(headers, h => string.Equals(h?.Trim(), name, StringComparison.OrdinalIgnoreCase));

            int iNR = idx("NumeroRegistro");
            int iNom = idx("Nombre");
            int iTel = idx("Telefono");
            int iCor = idx("Correo");
            int iDoc = idx("Documento");
            int iFN = idx("FechaNacimiento");
            int iEd = idx("Edad");

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;
                var parts = lines[i].Split(sep);
                string? get(int ix) => (ix >= 0 && ix < parts.Length) ? parts[ix]?.Trim() : null;

                list.Add(MapRow(
                    get(iNR), get(iNom), get(iTel), get(iCor), get(iDoc), get(iFN), get(iEd)
                ));
            }
            return list;
        }

        // ===== Mapeo común =====
        private static RegistroUsuarios.Models.Usuario MapRow(string? nro, string? nom, string? tel, string? cor, string? doc, string? fn, string? edad)
        {
            DateTime? fechaNac = null;
            if (!string.IsNullOrWhiteSpace(fn) && DateTime.TryParse(fn, out var parsed)) fechaNac = parsed;

            int? edadN = null;
            if (!string.IsNullOrWhiteSpace(edad) && int.TryParse(edad, out var e)) edadN = e;

            return new RegistroUsuarios.Models.Usuario
            {
                NumeroRegistro = nro?.Trim() ?? "",
                Nombre = nom?.Trim() ?? "",
                Telefono = string.IsNullOrWhiteSpace(tel) ? null : tel.Trim(),
                Correo = string.IsNullOrWhiteSpace(cor) ? null : cor.Trim(),
                Documento = string.IsNullOrWhiteSpace(doc) ? null : doc.Trim(),
                FechaNacimiento = fechaNac,
                Edad = edadN
            };
        }
        // Recarga desde BD -> mantiene 'all' y reaplica filtro
        private void Recargar()
        {
            var repo = new UsuarioRepository();

            // Trae todo y ordena por nombre para una vista consistente
            all = [.. repo.GetAll().OrderBy(u => u.Nombre)];

            AplicarFiltro(); // refresca el grid con el texto actual de búsqueda
        }

        // Filtro en memoria (rápido). Si quieres buscar en BD, usa repo.Search(...)
        private void AplicarFiltro()
        {
            string q = (txtBuscar.Text ?? string.Empty).Trim().ToLowerInvariant();

            var filtrados = string.IsNullOrEmpty(q)
                ? all
                : [.. all.Where(u =>
                       (u.Nombre ?? string.Empty).ToLowerInvariant().Contains(q) ||
                       (u.NumeroRegistro ?? string.Empty).ToLowerInvariant().Contains(q) ||
                       (u.Documento ?? string.Empty).ToLowerInvariant().Contains(q) ||
                       (u.Correo ?? string.Empty).ToLowerInvariant().Contains(q) ||
                       (u.Telefono ?? string.Empty).ToLowerInvariant().Contains(q)
                   )];

            data = new BindingList<Usuario>(filtrados);
            grid.DataSource = null;   // evita warnings de binding
            grid.DataSource = data;

            // Ocultar columnas solo si existen (null-safe)
            OcultarSiExiste(nameof(Usuario.Id));
            OcultarSiExiste(nameof(Usuario.FechaNacimiento));
            OcultarSiExiste(nameof(Usuario.Edad));
            OcultarSiExiste(nameof(Usuario.CreatedAt));
        }
        private void OcultarSiExiste(string colName)
        {
            var col = grid.Columns[colName];
            if (col is not null) col.Visible = false;
        }
        private Usuario? Seleccionado() => grid.CurrentRow?.DataBoundItem as Usuario;
       
        private void EditarSeleccionado()
        {
            var u = Seleccionado();
            if (u == null) return;

            using var dlg = new FrmRegistroUsuarios(u); // modo edición
            if (dlg.ShowDialog(this) == DialogResult.OK)
                Recargar(); // <- ya existe: refresca tras editar
        }

        private void EliminarSeleccionado()
        {
            var u = Seleccionado();
            if (u == null) return;

            var resp = MessageBox.Show(
                $"¿Eliminar a '{u.Nombre}' (Nº {u.NumeroRegistro})?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resp != DialogResult.Yes) return;

            try
            {
                new UsuarioRepository().DeleteById(u.Id);
                Recargar(); // <- ya existe: refresca tras eliminar
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class Rechazado
        {
            public string? NumeroRegistro { get; set; }
            public string? Nombre { get; set; }
            public string? Telefono { get; set; }
            public string? Correo { get; set; }
            public string? Documento { get; set; }
            public string Motivo { get; set; } = "";
        }

    }
}
