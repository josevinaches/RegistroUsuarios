using System;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace RegistroUsuarios.Forms
{
    public class FrmAcercaDe : Form
    {
        // PERSONALIZA ESTO:
        private const string WebUrl = "https://github.com/josevinaches/RegistroUsuarios_csAvanzado";
        private const string Email = "josevinaches@hotmail.es";

        public FrmAcercaDe()
        {
            Text = "Acerca de";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(16);

            // Icono de la app (si existe)
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            var asm = Assembly.GetExecutingAssembly();
            string product = asm.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? "RegistroUsuarios";
            string company = asm.GetCustomAttribute<AssemblyCompanyAttribute>()?.Company ?? "TidBit";
            string infoVer = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion
                             ?? asm.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version
                             ?? asm.GetName().Version?.ToString() ?? "1.0.0 ";

            var lblTitulo = new Label { AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold), Text = product };
            var lblVersion = new Label { AutoSize = true, Text = $"Versión: {infoVer}" };
            var lblCompany = new Label { AutoSize = true, Text = company };
            var lblCopy = new Label { AutoSize = true, Text = $"© {DateTime.Now:yyyy} {company}" };

            var txtDesc = new TextBox
            {
                ReadOnly = true,
                Multiline = true,
                Width = 440,
                Height = 110,
                BorderStyle = BorderStyle.None,
                TabStop = false,
                Text = "Gestión de usuarios, pagos y PDF.\r\nTecnologías: .NET 9, Windows Forms, Dapper, SQLite, QuestPDF."
            };

            var linkWeb = new LinkLabel { AutoSize = true, Text = WebUrl, TabStop = true };
            linkWeb.LinkClicked += (_, __) => Abrir(WebUrl);

            var linkMail = new LinkLabel { AutoSize = true, Text = Email, TabStop = true };
            linkMail.LinkClicked += (_, __) => Abrir($"mailto:{Email}");

            var btnOk = new Button { Text = "Aceptar", DialogResult = DialogResult.OK, AutoSize = true };

            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, AutoSize = true };
            layout.Controls.Add(lblTitulo);
            layout.Controls.Add(lblVersion);
            layout.Controls.Add(lblCompany);
            layout.Controls.Add(lblCopy);
            layout.Controls.Add(txtDesc);
            layout.Controls.Add(new Label { Text = "Web:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            layout.Controls.Add(linkWeb);
            layout.Controls.Add(new Label { Text = "Contacto:", AutoSize = true, Padding = new Padding(0, 8, 0, 0) });
            layout.Controls.Add(linkMail);
            layout.Controls.Add(btnOk);

            Controls.Add(layout);
            AcceptButton = btnOk;
        }

        private static void Abrir(string url)
        {
            try { Process.Start(new ProcessStartInfo(url) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show("No se pudo abrir: " + url + "\r\n" + ex.Message); }
        }
    }
}
