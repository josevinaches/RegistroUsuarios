using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using RegistroUsuarios.Data;
using RegistroUsuarios.Models;
using System.Globalization;
using System.Threading;
namespace RegistroUsuarios.Forms
{
    public partial class FrmPagosUsuario : Form
    {
        readonly Usuario _usuario;
        readonly PagoRepository _repo = new ();

        readonly DataGridView grid = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoGenerateColumns = true
        };

       readonly NumericUpDown numAnio = new() { Minimum = 2000, Maximum = 2100, Value = DateTime.Today.Year, Width = 80 };
      readonly  NumericUpDown numImporte = new() { DecimalPlaces = 2, Minimum = 0, Maximum = 100000, Value = 0, Width = 100 };
      readonly  TextBox txtIdent = new() { Width = 160, PlaceholderText = "Identificador..." };
      readonly   TextBox txtNotas = new()  { Width = 220, PlaceholderText = "Notas..." };

      readonly Button btnAsegurar = new() { Text = "Asegurar cuota anual" };
      readonly  Button btnMarcarPagado = new() { Text = "Marcar pagado" };
      readonly   Button btnEditarImporte = new() { Text = "Cambiar importe" };
      readonly Button btnGuardarNI = new() { Text = "Guardar Nota/ID" };
      readonly  Button btnEliminar = new() { Text = "Eliminar cuota" };
      readonly  Button btnAbonos = new() { Text = "Abonos..." };
      readonly  Label lblResumen = new() { AutoSize = true, Padding = new Padding(8, 8, 0, 0) };


        BindingList<Pago> data = [];

        public FrmPagosUsuario(Usuario usuario)
        {
            _usuario = usuario;
            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");

            Text = $"Pagos - {_usuario.Nombre} (Nº {_usuario.NumeroRegistro})";
            Width = 1000; Height = 560; StartPosition = FormStartPosition.CenterParent;

            var top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 72,
                Padding = new Padding(8),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };
            top.Controls.Add(new Label { Text = "Año:", AutoSize = true, Padding = new Padding(0, 8, 6, 0) });
            top.Controls.Add(numAnio);
            top.Controls.Add(new Label { Text = "Importe:", AutoSize = true, Padding = new Padding(8, 8, 6, 0) });
            top.Controls.Add(numImporte);
            top.Controls.Add(new Label { Text = "Identificador:", AutoSize = true, Padding = new Padding(8, 8, 6, 0) });
            top.Controls.Add(txtIdent);
            top.Controls.Add(new Label { Text = "Notas:", AutoSize = true, Padding = new Padding(8, 8, 6, 0) });
            top.Controls.Add(txtNotas);


            var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8) };
            actions.Controls.AddRange([btnAsegurar, btnMarcarPagado, btnEditarImporte, btnGuardarNI, btnEliminar,btnAbonos,lblResumen]);

            btnAsegurar.Click += (s, e) =>
            {
                _repo.EnsureAnual(_usuario.Id, (int)numAnio.Value, numImporte.Value, txtNotas.Text?.Trim(), txtIdent.Text?.Trim());
                Recargar();
            };

            btnAbonos.Click += (s, e) => {
                var p = Sel(); if (p == null) return;
                using var fa = new FrmAbonos(p.Id, p.Importe);
                if (fa.ShowDialog(this) == DialogResult.OK)
                    Recargar();
                ActualizarResumenSeleccion();
            };
            grid.SelectionChanged += (s, e) => ActualizarResumenSeleccion();
            void ActualizarResumenSeleccion()
            {
                var p = Sel();
                if (p == null) { lblResumen.Text = ""; return; }
                var rep = new AbonoRepository();
                decimal abonado = rep.TotalAbonado(p.Id);
                decimal pendiente = Math.Max(0m, p.Importe - abonado);
                lblResumen.Text =
                 $"Año: {p.Anio} → " +
                 $"Importe total: {p.Importe:0.00} € | " +
                 $"Abonado: {abonado:0.00} € | " +
                 $"Pendiente: {pendiente:0.00} €";

            }
            // Permitir que el punto (.) funcione como coma decimal
            numImporte.KeyPress += (s, e) =>
            {
                if (e.KeyChar == '.')
                {
                    e.KeyChar = ','; // sustituye por coma
                }
            };

            btnMarcarPagado.Click += (s, e) =>
            {
                var p = Sel(); if (p == null) return;
                _repo.MarcarPagado(p.Id, DateTime.Today);
                Recargar();
            };

            btnEditarImporte.Click += (s, e) =>
            {
                var p = Sel(); if (p == null) return;
                _repo.ActualizarImporte(p.Id, numImporte.Value);
                Recargar();
            };

            btnGuardarNI.Click += (s, e) =>
            {
                var p = Sel(); if (p == null) return;
                _repo.ActualizarNotasIdentificador(p.Id, txtNotas.Text?.Trim(), txtIdent.Text?.Trim());
                Recargar();
            };

            btnEliminar.Click += (s, e) =>
            {
                var p = Sel(); if (p == null) return;
                if (MessageBox.Show("¿Eliminar cuota seleccionada?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    _repo.Eliminar(p.Id);
                    Recargar();
                }
            };

            grid.CellClick += (s, e) => RellenarNI();
            grid.CellDoubleClick += (s, e) => RellenarNI();

            Controls.Add(grid);
            Controls.Add(actions);
            Controls.Add(top);

            Load += (s, e) => Recargar();
        }

        void Recargar()
        {
            var pagos = _repo.GetByUsuario(_usuario.Id).OrderByDescending(p => p.Anio).ToList();
            data = new BindingList<Pago>(pagos);
            grid.DataSource = null;
            grid.DataSource = data;

            // Ocultar columnas internas
            HideIfExists(nameof(Pago.Id));
            HideIfExists(nameof(Pago.UsuarioId));
            HideIfExists(nameof(Pago.CreatedAt));
            HideIfExists(nameof(Pago.EstaPagado));
            HideIfExists(nameof(Pago.Vencido));

            // Ajustar encabezados descriptivos
            RenameIfExists(nameof(Pago.Anio), "Año");
            RenameIfExists(nameof(Pago.Importe), "Importe (€)");
            RenameIfExists(nameof(Pago.FechaVencimiento), "Vencimiento");
            RenameIfExists(nameof(Pago.PagadoEn), "Pagado en");
            RenameIfExists(nameof(Pago.Identificador), "Identificador");
            RenameIfExists(nameof(Pago.Notas), "Notas");

            // Función auxiliar
            void RenameIfExists(string colName, string header)
            {
                var col = grid.Columns[colName];
                if (col != null) col.HeaderText = header;
            }

            // Columna calculada "Estado"
            if (grid.Columns["Estado"] == null)
            {
                grid.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Estado",
                    HeaderText = "Estado",
                    ReadOnly = true
                });
              

            }

            
            

            // Rellenar Estado en CellFormatting
            grid.CellFormatting -= Grid_CellFormatting;
            grid.CellFormatting += Grid_CellFormatting;
        }

        void Grid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var col = grid.Columns[e.ColumnIndex];
            if (col == null || col.Name != "Estado") return;

            if (grid.Rows[e.RowIndex].DataBoundItem is Pago pago)
            {
                e.Value = pago.EstaPagado ? "Pagado" : (pago.Vencido ? "Vencido" : "Pendiente");
                e.FormattingApplied = true;
            }
        }

        void RellenarNI()
        {
            Usuario usuario = _usuario;
            var p = Sel(); if (p == null) return;
            numAnio.Value = Math.Min(Math.Max(p.Anio, (int)numAnio.Minimum), (int)numAnio.Maximum);
            numImporte.Value = p.Importe >= numImporte.Minimum && p.Importe <= numImporte.Maximum ? p.Importe : numImporte.Minimum;
            txtIdent.ReadOnly = true;   // Bloquea edición manual
            txtIdent.Text = $"{usuario.NumeroRegistro}-{DateTime.Today.Year}";
            txtIdent.Text = p.Identificador ?? "";
            txtNotas.Text = p.Notas ?? "";
            // Cuando inicies el formulario de nuevo pago
           


        }

        void HideIfExists(string colName)
        {
            var col = grid.Columns[colName];
            if (col != null) col.Visible = false;
        }

        void ShowIfExists(string colName)
        {
            var col = grid.Columns[colName];
            if (col != null) col.Visible = true;
        }

        Pago? Sel() => grid.CurrentRow?.DataBoundItem as Pago;
        
    }
}
