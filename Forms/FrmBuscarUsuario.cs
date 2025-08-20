using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using RegistroUsuarios.Data;
using RegistroUsuarios.Models;
using Timer = System.Windows.Forms.Timer;

namespace RegistroUsuarios.Forms
{
    public partial class FrmBuscarUsuario : Form
    {
       readonly TextBox txtQ = new() { Width = 320, PlaceholderText = "Buscar por nombre, Nº, DNI/NIE..." };
       readonly Button btnPrev = new() { Text = "◀" };
       readonly Button btnNext = new() { Text = "▶" };
        readonly Label lblPage = new() { AutoSize = true, Padding = new Padding(8, 8, 0, 0) };
       readonly Button btnPagos = new() { Text = "Pagos..." };
       readonly Button btnCerrar = new() { Text = "Cerrar" };
        readonly DataGridView grid = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            MultiSelect = false,
        };

        readonly UsuarioRepository repo = new();
        BindingList<Usuario> data = [];

        int page = 1;
        const int pageSize = 100;
        readonly Timer debounce = new() { Interval = 300 };

        public FrmBuscarUsuario()
        {
            Text = "Buscar usuario";
            Width = 900; Height = 520; StartPosition = FormStartPosition.CenterParent;

            var top = new FlowLayoutPanel()
            {
                Dock = DockStyle.Top,
                Height = 44,
                Padding = new Padding(8),
                FlowDirection = FlowDirection.LeftToRight
            };
            top.Controls.Add(new Label { Text = "Buscar:", AutoSize = true, Padding = new Padding(0, 10, 6, 0) });
            top.Controls.Add(txtQ);
            top.Controls.Add(btnPrev);
            top.Controls.Add(btnNext);
            top.Controls.Add(lblPage);
            top.Controls.Add(btnPagos);
            top.Controls.Add(btnCerrar);

            Controls.Add(grid);
            Controls.Add(top);

            grid.RowHeadersVisible = false;
            grid.DataBindingComplete += (_, __) => OcultarColumnas();

            txtQ.TextChanged += (_, __) => { debounce.Stop(); debounce.Start(); };
            debounce.Tick += (_, __) => { debounce.Stop(); page = 1; Cargar(); };

            btnPrev.Click += (_, __) => { if (page > 1) { page--; Cargar(); } };
            btnNext.Click += (_, __) => { page++; Cargar(); };
            btnCerrar.Click += (_, __) => Close();
            btnPagos.Click += (_, __) => AbrirPagos();

            grid.CellDoubleClick += (_, __) => AbrirPagos();
            grid.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { AbrirPagos(); e.Handled = true; } };

            Load += (_, __) => Cargar(); // solo una vez
        }

        void OcultarColumnas()
        {
            string[] ocultar = [
                nameof(Usuario.Id),
                nameof(Usuario.FechaNacimiento),
                nameof(Usuario.Edad),
                nameof(Usuario.CreatedAt)
            ];
            foreach (var col in ocultar)
                if (grid.Columns.Contains(col))
                    grid.Columns[col]!.Visible = false;
        }

        void Cargar()
        {
            var q = txtQ.Text.Trim();
            int skip = (page - 1) * pageSize;

            var list = repo.Search(q, pageSize, skip).ToList();
            if (list.Count == 0 && page > 1)
            {
                page--;
                skip = (page - 1) * pageSize;
                list = [.. repo.Search(q, pageSize, skip)];
            }

            data = new BindingList<Usuario>(list);
            grid.DataSource = data; // DataBindingComplete -> OcultarColumnas()

            lblPage.Text = $"Página {page} (máx {pageSize} resultados)";
        }

        void AbrirPagos()
        {
            if (grid.CurrentRow?.DataBoundItem is Usuario u)
                new FrmPagosUsuario(u).ShowDialog(this);
        }
    }
}
