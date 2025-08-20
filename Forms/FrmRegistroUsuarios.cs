using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using RegistroUsuarios.Data;
using RegistroUsuarios.Models;
using RegistroUsuarios.Utils;
namespace RegistroUsuarios.Forms
{
   
    public class FrmRegistroUsuarios : Form
    {
        
        readonly TextBox txtNombre = new ();
        readonly TextBox txtTelefono = new ();
        readonly TextBox txtCorreo = new ();
        readonly TextBox txtDocumento = new ();
        DateTimePicker dtpNacimiento = new ();
        NumericUpDown numEdad = new ();
        readonly TextBox txtNumeroRegistro = new ();

        Button btnGuardar = new Button();
        Button btnLimpiar = new Button();
        Button btnVolver = new Button();

        UsuarioRepository repo = new UsuarioRepository();
        private bool _editMode = false;
        private int _editingId = 0;

        public FrmRegistroUsuarios()
        {
            txtNumeroRegistro.TextChanged += (s, e) => ToggleGuardar();
            txtNombre.TextChanged += (s, e) => ToggleGuardar();
            ToggleGuardar();

            void ToggleGuardar()
            {
                btnGuardar.Enabled = !string.IsNullOrWhiteSpace(txtNumeroRegistro.Text)
                                  && !string.IsNullOrWhiteSpace(txtNombre.Text);
            }
            Text = "Registrar usuario";
            Width = 520;
            Height = 420;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            var lblNombre = new Label(){ Text = "Nombre*", AutoSize = true };
            var lblTelefono = new Label(){ Text = "Teléfono", AutoSize = true };
            var lblCorreo = new Label(){ Text = "Correo", AutoSize = true };
            var lblDocumento = new Label(){ Text = "DNI/NIE", AutoSize = true };
            var lblNacimiento = new Label(){ Text = "Fecha nac.", AutoSize = true };
            var lblEdad = new Label(){ Text = "Edad", AutoSize = true };
            var lblNumero = new Label(){ Text = "Nº Registro*", AutoSize = true };

            dtpNacimiento.Format = DateTimePickerFormat.Short;
            dtpNacimiento.ValueChanged += (s,e) => numEdad.Value = CalcularEdad(dtpNacimiento.Value);

            numEdad.Minimum = 0;
            numEdad.Maximum = 120;
            numEdad.ReadOnly = true;
            numEdad.TabStop = false;

            btnGuardar.Text = "Guardar";
            btnLimpiar.Text = "Limpiar";
            btnVolver.Text = "Volver";

            int x1 = 30, x2 = 160, y = 30, sep = 35, w = 300;

            Colocar(lblNombre, x1, y); Colocar(txtNombre, x2, y, w); y += sep;
            Colocar(lblTelefono, x1, y); Colocar(txtTelefono, x2, y, w); y += sep;
            Colocar(lblCorreo, x1, y); Colocar(txtCorreo, x2, y, w); y += sep;
            Colocar(lblDocumento, x1, y); Colocar(txtDocumento, x2, y, w); y += sep;
            Colocar(lblNacimiento, x1, y); Colocar(dtpNacimiento, x2, y, 140); y += sep;
            Colocar(lblEdad, x1, y); Colocar(numEdad, x2, y, 60); y += sep;
            Colocar(lblNumero, x1, y); Colocar(txtNumeroRegistro, x2, y, 140); y += sep + 10;

            btnGuardar.SetBounds(x2, y, 100, 35);
            btnLimpiar.SetBounds(x2 + 110, y, 100, 35);
            btnVolver.SetBounds(x2 + 220, y, 100, 35);

            btnGuardar.Click += Guardar_Click;
            btnLimpiar.Click += (s,e)=> Limpiar();
            btnVolver.Click += (s,e)=> Close();
            txtDocumento.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtDocumento.Text)) return;
                var auto = DocumentoHelper.AutocompletarLetra(txtDocumento.Text);
                if (auto != null) txtDocumento.Text = auto;

                if (!DocumentoHelper.EsValido(txtDocumento.Text))
                    MessageBox.Show("DNI/NIE no válido.");
            };


            Controls.AddRange(new Control[]{ lblNombre, txtNombre, lblTelefono, txtTelefono, lblCorreo, txtCorreo,
                lblDocumento, txtDocumento, lblNacimiento, dtpNacimiento, lblEdad, numEdad, lblNumero, txtNumeroRegistro,
                btnGuardar, btnLimpiar, btnVolver });
        }
        // Constructor para edición
        public FrmRegistroUsuarios(Usuario existente) : this()
        {
            _editMode = true;
            _editingId = existente.Id;
            Text = "Editar usuario";

            txtNombre.Text = existente.Nombre;
            txtTelefono.Text = existente.Telefono ?? "";
            txtCorreo.Text = existente.Correo ?? "";
            txtDocumento.Text = existente.Documento ?? "";
            txtNumeroRegistro.Text = existente.NumeroRegistro;
            numEdad.Value = existente.Edad ?? 0;
            dtpNacimiento.Value = existente.FechaNacimiento ?? DateTime.Today;
        }
        private bool ValidarFormulario()
        {

            // Requeridos
            if (string.IsNullOrWhiteSpace(txtNumeroRegistro.Text))
            {
                MessageBox.Show("El Nº de registro es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumeroRegistro.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El Nombre es obligatorio.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            // Normaliza espacios
            txtNumeroRegistro.Text = txtNumeroRegistro.Text.Trim();
            txtNombre.Text = txtNombre.Text.Trim();

            return true;
        }

        private void Guardar_Click(object? sender, EventArgs e)
        {

            if (!ValidarFormulario()) return;

            // 📌 Aquí la validación del DNI/NIE
            if (!string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                var auto = DocumentoHelper.AutocompletarLetra(txtDocumento.Text);
                if (auto != null) txtDocumento.Text = auto;

                if (!DocumentoHelper.EsValido(txtDocumento.Text))
                {
                    MessageBox.Show("DNI/NIE no válido (letra incorrecta).",
                        "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDocumento.Focus();
                    return;
                }
            }
            // Documento: exigir letra correcta si viene informado
            if (!string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                var docOk = DocumentoHelper.ForzarConLetra(txtDocumento.Text);
                if (docOk is null)
                {
                    MessageBox.Show("DNI/NIE no válido (falta o letra incorrecta).",
                                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDocumento.Focus();
                    return;
                }
                txtDocumento.Text = docOk; // ya con letra correcta
            }
            var repo = new UsuarioRepository();

            if (_editMode)
            {
                var u = new Usuario
                {
                    Id = _editingId,
                    NumeroRegistro = txtNumeroRegistro.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                    Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim(),
                    Documento = string.IsNullOrWhiteSpace(txtDocumento.Text) ? null : txtDocumento.Text.Trim(),
                    FechaNacimiento = dtpNacimiento.Value,
                    Edad = (int)numEdad.Value
                };
                repo.Update(u);
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                var u = new Usuario
                {
                    NumeroRegistro = txtNumeroRegistro.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = string.IsNullOrWhiteSpace(txtTelefono.Text) ? null : txtTelefono.Text.Trim(),
                    Correo = string.IsNullOrWhiteSpace(txtCorreo.Text) ? null : txtCorreo.Text.Trim(),
                    Documento = string.IsNullOrWhiteSpace(txtDocumento.Text) ? null : txtDocumento.Text.Trim(),
                    FechaNacimiento = dtpNacimiento.Value,
                    Edad = (int)numEdad.Value,
                    CreatedAt = DateTime.Now
                };
                repo.Add(u);
                DialogResult = DialogResult.OK;
                Close();
            }

        }

        bool Validar()
        {
           

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Nombre es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus(); return false;
            }
            if (string.IsNullOrWhiteSpace(txtNumeroRegistro.Text))
            {
                MessageBox.Show("Nº de Registro es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNumeroRegistro.Focus(); return false;
            }
            if (!string.IsNullOrWhiteSpace(txtCorreo.Text) && !Regex.IsMatch(txtCorreo.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Correo no válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCorreo.Focus(); return false;
            }
            if (!string.IsNullOrWhiteSpace(txtTelefono.Text) && !Regex.IsMatch(txtTelefono.Text, @"^[0-9+\-\s]{6,}$"))
            {
                MessageBox.Show("Teléfono no válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus(); return false;
            }
            return true;
        }

        int CalcularEdad(DateTime nacimiento)
        {
            var hoy = DateTime.Today;
            int edad = hoy.Year - nacimiento.Year;
            if (nacimiento.Date > hoy.AddYears(-edad)) edad--;
            return Math.Max(0, edad);
        }

        void Limpiar()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDocumento.Clear();
            dtpNacimiento.Value = DateTime.Today;
            numEdad.Value = 0;
            txtNumeroRegistro.Clear();
            txtNombre.Focus();
        }

        static void Colocar(Control c, int x, int y, int w = 120, int h = 25) => c.SetBounds(x, y, w, h);
    }
}
