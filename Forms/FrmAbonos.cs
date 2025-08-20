using RegistroUsuarios.Data;
using RegistroUsuarios.Models;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace RegistroUsuarios.Forms
{
    public partial class FrmAbonos : Form
    {
        readonly int _pagoId;
        readonly decimal _importeTotal;
        readonly AbonoRepository _repo;
        readonly PagoRepository pagoRepo = new();

        readonly DataGridView grid = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoGenerateColumns = false,
            AllowUserToAddRows = false
        };

        readonly DateTimePicker dtpFecha = new() { Format = DateTimePickerFormat.Short, Width = 110, Value = DateTime.Today };
        readonly NumericUpDown numMonto = new()
        {
            DecimalPlaces = 2,
            Minimum = 0,
            Maximum = 1_000_000,
            Width = 100,
            Increment = 0.50m,
            ThousandsSeparator = true,
            TextAlign = HorizontalAlignment.Right
        };
        readonly TextBox txtMedio = new() { Width = 120, PlaceholderText = "Medio pago" };
        readonly TextBox txtRef = new() { Width = 140, PlaceholderText = "Ref/Transacción" };
        readonly TextBox txtNotas = new() { Width = 200, PlaceholderText = "Notas..." };

        readonly Button btnAgregar = new() { Text = "Agregar" };
        readonly Button btnEditar = new() { Text = "Editar" };
        readonly Button btnEliminar = new() { Text = "Eliminar" };
        readonly Button btnCancelar = new() { Text = "Cancelar", Visible = false };
        readonly Label lblTotales = new() { AutoSize = true, Padding = new Padding(8, 10, 0, 0) };

        BindingList<Abono> data = [];
        int? _editId = null;
        decimal _montoOriginal = 0m;

        public FrmAbonos(int pagoId, decimal importeTotal, string? connectionString = null)
        {
            _pagoId = pagoId;
            _importeTotal = importeTotal;
            _repo = new AbonoRepository(connectionString);

            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("es-ES");

            Text = "Abonos del pago";
            Width = 1300; Height = 560; StartPosition = FormStartPosition.CenterParent;

            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, Padding = new Padding(8) };
            top.Controls.AddRange([
                new Label{ Text="Fecha:", AutoSize = true, Padding=new Padding(0,10,6,0)}, dtpFecha,
                new Label{ Text="Monto:", AutoSize = true, Padding=new Padding(8,10,6,0)}, numMonto,
                txtMedio, txtRef, txtNotas, btnAgregar, btnEditar, btnEliminar, btnCancelar, lblTotales
            ]);

            numMonto.KeyPress += (s, e) => { if (e.KeyChar == '.') e.KeyChar = ','; };

            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; if (_editId is null) Agregar(); else GuardarEdicion(); }
                else if (e.KeyCode == Keys.Delete) { e.SuppressKeyPress = true; EliminarSeleccionado(); }
                else if (e.KeyCode == Keys.Escape && _editId is not null) { CancelarEdicion(); }
            };

            btnAgregar.Click += (s, e) => { if (_editId is null) Agregar(); else GuardarEdicion(); };
            btnEditar.Click += (s, e) => EditarSeleccionado();
            btnEliminar.Click += (s, e) => EliminarSeleccionado();
            btnCancelar.Click += (s, e) => CancelarEdicion();
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditarSeleccionado(); };

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Abono.FechaAbono),
                HeaderText = "Fecha",
                DefaultCellStyle = { Format = "d" },
                FillWeight = 80
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(Abono.Monto),
                HeaderText = "Monto",
                DefaultCellStyle = { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight },
                FillWeight = 70
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Abono.MedioPago), HeaderText = "Medio", FillWeight = 90 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Abono.RefTransaccion), HeaderText = "Referencia", FillWeight = 110 });
            grid.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(Abono.Notas), HeaderText = "Notas", FillWeight = 200 });

            grid.DataBindingComplete += (s, e) => grid.AutoResizeColumns();

            Controls.Add(grid);
            Controls.Add(top);

            Load += (s, e) => Recargar();
        }

        void Agregar()
        {
            try
            {
                var a = new Abono
                {
                    PagoId = _pagoId,
                    FechaAbono = dtpFecha.Value.Date,
                    Monto = numMonto.Value,
                    MedioPago = string.IsNullOrWhiteSpace(txtMedio.Text) ? null : txtMedio.Text.Trim(),
                    RefTransaccion = string.IsNullOrWhiteSpace(txtRef.Text) ? null : txtRef.Text.Trim(),
                    Notas = string.IsNullOrWhiteSpace(txtNotas.Text) ? null : txtNotas.Text.Trim(),
                    CreatedAt = DateTime.Now
                };

                if (!ValidarMonto(a.Monto, permitirExtra: 0m)) return;

                _repo.Add(a);
                pagoRepo.Recalcular(_pagoId);   // ← recalcula estado del pago
                LimpiarEntrada();
                Recargar();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el abono.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void EditarSeleccionado()
        {
            if (grid.CurrentRow?.DataBoundItem is not Abono ab) return;

            _editId = ab.Id;
            _montoOriginal = ab.Monto;

            dtpFecha.Value = ab.FechaAbono;
            AjustarMaximoMonto(extraPermitido: _montoOriginal);
            if (numMonto.Maximum < ab.Monto) numMonto.Maximum = ab.Monto;
            numMonto.Value = ab.Monto;

            txtMedio.Text = ab.MedioPago ?? "";
            txtRef.Text = ab.RefTransaccion ?? "";
            txtNotas.Text = ab.Notas ?? "";

            btnAgregar.Text = "Guardar";
            btnCancelar.Visible = true;
            txtMedio.Focus();
        }

        void GuardarEdicion()
        {
            if (_editId is null) return;

            try
            {
                var a = new Abono
                {
                    Id = _editId.Value,
                    PagoId = _pagoId,
                    FechaAbono = dtpFecha.Value.Date,
                    Monto = numMonto.Value,
                    MedioPago = string.IsNullOrWhiteSpace(txtMedio.Text) ? null : txtMedio.Text.Trim(),
                    RefTransaccion = string.IsNullOrWhiteSpace(txtRef.Text) ? null : txtRef.Text.Trim(),
                    Notas = string.IsNullOrWhiteSpace(txtNotas.Text) ? null : txtNotas.Text.Trim(),
                    CreatedAt = DateTime.Now
                };

                if (!ValidarMonto(a.Monto, permitirExtra: _montoOriginal)) return;

                _repo.Update(a);
                pagoRepo.Recalcular(_pagoId);   // ← recalcula estado del pago
                CancelarEdicion();
                Recargar();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo actualizar el abono.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void EliminarSeleccionado()
        {
            if (grid.CurrentRow?.DataBoundItem is not Abono ab) return;

            if (MessageBox.Show("¿Eliminar abono seleccionado?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _repo.Delete(ab.Id);
                pagoRepo.Recalcular(_pagoId);   // ← recalcula estado del pago (si eliminas todos, pasa a pendiente)
                if (_editId == ab.Id) CancelarEdicion();
                Recargar();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminar el abono.\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void CancelarEdicion()
        {
            _editId = null;
            _montoOriginal = 0m;
            btnAgregar.Text = "Agregar";
            btnCancelar.Visible = false;
            LimpiarEntrada();
            AjustarMaximoMonto(extraPermitido: 0m);
        }

        bool ValidarMonto(decimal monto, decimal permitirExtra)
        {
            if (monto <= 0)
            {
                MessageBox.Show("El monto debe ser mayor que 0.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            decimal abonado = _repo.TotalAbonado(_pagoId);
            decimal pendienteAntes = Math.Max(0m, _importeTotal - abonado);
            decimal limite = pendienteAntes + permitirExtra;

            if (monto > limite)
            {
                MessageBox.Show($"El monto excede el máximo permitido ({limite:N2}).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        void LimpiarEntrada()
        {
            dtpFecha.Value = DateTime.Today;
            numMonto.Value = 0;
            txtMedio.Clear(); txtRef.Clear(); txtNotas.Clear();
        }

        void AjustarMaximoMonto(decimal extraPermitido)
        {
            decimal abonado = _repo.TotalAbonado(_pagoId);
            decimal pendiente = Math.Max(0m, _importeTotal - abonado);
            numMonto.Maximum = Math.Max(0m, pendiente + extraPermitido);
        }

        void Recargar()
        {
            var list = _repo.GetByPago(_pagoId).ToList();
            data = new BindingList<Abono>(list);
            grid.DataSource = data;

            decimal abonado = _repo.TotalAbonado(_pagoId);
            decimal pendiente = Math.Max(0m, _importeTotal - abonado);

            numMonto.Maximum = Math.Max(0m, pendiente + (_editId is null ? 0m : _montoOriginal));
            lblTotales.Text = $"Abonado: {abonado:N2}  |  Pendiente: {pendiente:N2}  |  Total: {_importeTotal:N2}";
        }
    }
}
