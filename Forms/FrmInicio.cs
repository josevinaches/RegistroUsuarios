//using System;
//using System.Windows.Forms;

//namespace RegistroUsuarios.Forms
//{
//    public class FrmInicio : Form
//    {
//        private readonly Button btnRegistrar = new() { Text = "&Registrar usuario" };
//        private readonly Button btnListar = new() { Text = "&Listar usuarios" };
//        private readonly Button btnPdf = new() { Text = "Generar &PDF" };
//        private readonly Button btnSalir = new() { Text = "&Salir" };
//        private readonly Button btnPagos = new() { Text = "&Pagos..." };
//        private readonly Button btnDemo = new() { Text = "Cargar &DEMO" };

//        private readonly MenuStrip mainMenu = new();
//        private readonly ToolStripMenuItem mArchivo = new("&Archivo");
//        private readonly ToolStripMenuItem mAyuda = new("&Ayuda");

//        public FrmInicio()
//        {
//            Text = "Registro de Usuarios - CONTABILIDAD";
//            StartPosition = FormStartPosition.CenterScreen;
//            FormBorderStyle = FormBorderStyle.FixedDialog;
//            MaximizeBox = false;
//            MinimizeBox = false;
//            ClientSize = new System.Drawing.Size(420, 260);

//            // Menú
//            var miRegistrar = new ToolStripMenuItem("Registrar usuario", null, (_, __) => AccionRegistrar());
//            var miListar = new ToolStripMenuItem("Listar usuarios", null, (_, __) => AccionListar());
//            var miPdf = new ToolStripMenuItem("Generar PDF", null, (_, __) => AccionPdf());
//            var miPagos = new ToolStripMenuItem("Pagos...", null, (_, __) => AccionPagos());
//            var miDemo = new ToolStripMenuItem("Cargar DEMO", null, (_, __) => AccionDemo());
//            var miSalir = new ToolStripMenuItem("Salir", null, (_, __) => Close());
//            var miAcerca = new ToolStripMenuItem("Acerca de...", null, (_, __) => AccionAcerca());

//            mArchivo.DropDownItems.AddRange([miRegistrar, miListar, miPdf, miPagos, miDemo, new ToolStripSeparator(), miSalir]);
//            mAyuda.DropDownItems.Add(miAcerca);

//            mainMenu.Items.AddRange([mArchivo, mAyuda]);
//            mainMenu.Dock = DockStyle.Top;

//            // Tabla de botones (2x3)
//            var botonesTable = new TableLayoutPanel
//            {
//                Dock = DockStyle.Fill,
//                ColumnCount = 2,
//                RowCount = 3,
//                Padding = new Padding(16)
//            };
//            botonesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
//            botonesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
//            for (int i = 0; i < 3; i++)
//                botonesTable.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));

//            foreach (var b in new[] { btnRegistrar, btnListar, btnPdf, btnSalir, btnPagos, btnDemo })
//            {
//                b.Dock = DockStyle.Fill;
//                b.Height = 44;
//            }

//            // Añadir botones a la tabla
//            botonesTable.Controls.Add(btnRegistrar, 0, 0);
//            botonesTable.Controls.Add(btnListar, 1, 0);
//            botonesTable.Controls.Add(btnPdf, 0, 1);
//            botonesTable.Controls.Add(btnSalir, 1, 1);
//            botonesTable.Controls.Add(btnPagos, 0, 2);
//            botonesTable.Controls.Add(btnDemo, 1, 2);

//            // Contenedor principal
//            var mainPanel = new TableLayoutPanel
//            {
//                Dock = DockStyle.Fill,
//                RowCount = 2
//            };
//            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));  // menú
//            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // botones
//            mainPanel.Controls.Add(mainMenu, 0, 0);
//            mainPanel.Controls.Add(botonesTable, 0, 1);

//            Controls.Add(mainPanel);

//            // Eventos botones
//            btnRegistrar.Click += (_, __) => AccionRegistrar();
//            btnListar.Click += (_, __) => AccionListar();
//            btnPdf.Click += (_, __) => AccionPdf();
//            btnPagos.Click += (_, __) => AccionPagos();
//            btnDemo.Click += (_, __) => AccionDemo();
//            btnSalir.Click += (_, __) => Close();
//        }

//        // Acciones
//        private void AccionRegistrar() => new FrmRegistroUsuarios().ShowDialog(this);
//        private void AccionListar() => new FrmListadoUsuarios().ShowDialog(this);
//        private void AccionPagos() => new FrmBuscarUsuario().ShowDialog(this);
//        private void AccionPdf()
//        {
//            try { Pdf.ReporteUsuarios.Generar(); }
//            catch (Exception ex) { MessageBox.Show("Error PDF: " + ex.Message); }
//        }
//        private void AccionDemo()
//        {
//            try
//            {
//                var uid = RegistroUsuarios.Data.Demo.Run();
//                var u = new RegistroUsuarios.Models.Usuario { Id = uid, NumeroRegistro = "TEST-0001", Nombre = "Juan Pérez (DEMO)" };
//                new FrmPagosUsuario(u).ShowDialog(this);
//            }
//            catch (Exception ex) { MessageBox.Show("Error DEMO: " + ex.Message); }
//        }
//        private void AccionAcerca()
//        {
//            MessageBox.Show("RegistroUsuarios\nVersión: " + Application.ProductVersion, "Acerca de");
//        }
//    }
//}

using System;
using System.Windows.Forms;

namespace RegistroUsuarios.Forms
{
    public class FrmInicio : Form
    {
        private readonly Button btnRegistrar = new() { Text = "&Registrar usuario" };
        private readonly Button btnListar = new() { Text = "&Listar usuarios" };
        private readonly Button btnPdf = new() { Text = "Generar &PDF" };
        private readonly Button btnSalir = new() { Text = "&Salir" };
        private readonly Button btnPagos = new() { Text = "&Pagos..." };
        private readonly Button btnDemo = new() { Text = "Cargar &DEMO" };

        private readonly MenuStrip mainMenu = new();
        private readonly ToolStripMenuItem mArchivo = new("&Archivo");
        private readonly ToolStripMenuItem mAyuda = new("&Ayuda");

        public FrmInicio()
        {
            Text = "Registro de Usuarios - CONTABILIDAD";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new System.Drawing.Size(420, 260);
            AutoScaleMode = AutoScaleMode.Dpi; // mejor para pantallas HiDPI
            KeyPreview = true;                 // para Esc y F1

            // ===== Menú =====
            var miRegistrar = new ToolStripMenuItem("Registrar usuario", null, (_, __) => AccionRegistrar()) { ShortcutKeys = Keys.Control | Keys.R };
            var miListar = new ToolStripMenuItem("Listar usuarios", null, (_, __) => AccionListar()) { ShortcutKeys = Keys.Control | Keys.L };
            var miPdf = new ToolStripMenuItem("Generar PDF", null, (_, __) => AccionPdf()) { ShortcutKeys = Keys.Control | Keys.P };
            var miPagos = new ToolStripMenuItem("Pagos...", null, (_, __) => AccionPagos()) { ShortcutKeys = Keys.Control | Keys.G };
            var miDemo = new ToolStripMenuItem("Cargar DEMO", null, (_, __) => AccionDemo()) { ShortcutKeys = Keys.Control | Keys.D };
            var miSalir = new ToolStripMenuItem("Salir", null, (_, __) => Close()) { ShortcutKeys = Keys.Control | Keys.Q };
            var miAcerca = new ToolStripMenuItem("Acerca de...", null, (_, __) => AccionAcerca()) { ShortcutKeys = Keys.F1 };

            mArchivo.DropDownItems.AddRange(new ToolStripItem[] { miRegistrar, miListar, miPdf, miPagos, miDemo, new ToolStripSeparator(), miSalir });
            mAyuda.DropDownItems.Add(miAcerca);

            mainMenu.Items.AddRange(new ToolStripItem[] { mArchivo, mAyuda });
            mainMenu.Dock = DockStyle.Top;
            MainMenuStrip = mainMenu;

            // ===== Tabla de botones (2x3), sin solapes =====
            var botonesTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(16)
            };
            botonesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            botonesTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int i = 0; i < 3; i++)
                botonesTable.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));

            foreach (var b in new[] { btnRegistrar, btnListar, btnPdf, btnSalir, btnPagos, btnDemo })
            {
                b.Dock = DockStyle.Fill;
                b.Margin = new Padding(6);
                b.MinimumSize = new System.Drawing.Size(0, 40);
                b.TabStop = true;
            }

            botonesTable.Controls.Add(btnRegistrar, 0, 0);
            botonesTable.Controls.Add(btnListar, 1, 0);
            botonesTable.Controls.Add(btnPdf, 0, 1);
            botonesTable.Controls.Add(btnSalir, 1, 1);
            botonesTable.Controls.Add(btnPagos, 0, 2);
            botonesTable.Controls.Add(btnDemo, 1, 2);

            // ===== Contenedor principal =====
            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2
            };
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // menú
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));      // botones
            mainPanel.Controls.Add(mainMenu, 0, 0);
            mainPanel.Controls.Add(botonesTable, 0, 1);

            Controls.Add(mainPanel);

            // ===== Eventos botones =====
            btnRegistrar.Click += (_, __) => AccionRegistrar();
            btnListar.Click += (_, __) => AccionListar();
            btnPdf.Click += (_, __) => AccionPdf();
            btnPagos.Click += (_, __) => AccionPagos();
            btnDemo.Click += (_, __) => AccionDemo();
            btnSalir.Click += (_, __) => Close();

            // ===== Teclas rápidas globales =====
            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape) Close();
                else if (e.KeyCode == Keys.F1) AccionAcerca();
            };
        }

        // ===== Acciones =====
        private void AccionRegistrar() { using var f = new FrmRegistroUsuarios(); f.ShowDialog(this); }
        private void AccionListar() { using var f = new FrmListadoUsuarios(); f.ShowDialog(this); }
        private void AccionPagos() { using var f = new FrmBuscarUsuario(); f.ShowDialog(this); }

        private void AccionPdf()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                Pdf.ReporteUsuarios.Generar();
                MessageBox.Show("PDF generado correctamente.", "PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar PDF:\r\n" + ex.Message, "PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void AccionDemo()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                var uid = RegistroUsuarios.Data.Demo.Run();
                var u = new RegistroUsuarios.Models.Usuario { Id = uid, NumeroRegistro = "TEST-0001", Nombre = "Juan Pérez (DEMO)" };
                using var f = new FrmPagosUsuario(u);
                f.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error DEMO:\r\n" + ex.Message, "DEMO", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void AccionAcerca()
        {
            using var f = new FrmAcercaDe();
            f.ShowDialog(this);
        }
    }

}

