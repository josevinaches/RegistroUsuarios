using System;
using System.Linq;
using System.Windows.Forms;
using RegistroUsuarios.Data;
using RegistroUsuarios.Models;

namespace RegistroUsuarios.Forms
{
    public partial class FrmElegirUsuario : Form
    {
        ComboBox cbo = new ComboBox() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 320 };
        Button btnAbrir = new () { Text = "Abrir pagos", Width = 120 };
        Button btnCancelar = new () { Text = "Cancelar", Width = 120 };

        public FrmElegirUsuario()
        {
            Text = "Elegir usuario";
            Width = 500; Height = 140; StartPosition = FormStartPosition.CenterParent;
            var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(12), FlowDirection = FlowDirection.LeftToRight, WrapContents = false };
            panel.Controls.Add(new Label { Text = "Usuario:", AutoSize = true, Padding = new Padding(0, 8, 8, 0) });
            panel.Controls.Add(cbo);
            panel.Controls.Add(btnAbrir);
            panel.Controls.Add(btnCancelar);
            Controls.Add(panel);

            Load += (s, e) =>
            {
                var repo = new UsuarioRepository();
                var usuarios = repo.GetAll().OrderBy(u => u.Nombre).ToList();
                cbo.DataSource = usuarios;
                cbo.DisplayMember = nameof(Usuario.Nombre);
                cbo.ValueMember = nameof(Usuario.Id);
            };

            btnAbrir.Click += (s, e) =>
            {
                if (cbo.SelectedItem is Usuario u)
                    new FrmPagosUsuario(u).ShowDialog(this);
            };
            btnCancelar.Click += (s, e) => Close();
        }
    }
}

