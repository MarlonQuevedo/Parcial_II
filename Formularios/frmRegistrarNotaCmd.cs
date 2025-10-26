using System;
using System.Windows.Forms;
using System.Drawing;
using Cliente.Clases;
using Cliente.UoW;

namespace Cliente.Formularios
{
    public partial class frmRegistrarNotaCmd : Form
    {
        private readonly UnitOfWork _uow = new UnitOfWork();
        private readonly int _id;
        private EstudianteNota? _entidad;

        public frmRegistrarNotaCmd(int id)
        {
            _id = id;
            InitializeComponent();
            txtLaboratorio.KeyPress += SoloNumeroConDecimal;
            txtParcial.KeyPress += SoloNumeroConDecimal;
            txtAsistencia.KeyPress += SoloNumeroConDecimal;
            // Placeholders
            SetPlaceholder(txtNombre, "Nombre completo");
            SetPlaceholder(txtCodigo, "Código (ej. A123)");
            SetPlaceholder(txtLaboratorio, "Laboratorio (0-10)");
            SetPlaceholder(txtParcial, "Parcial (0-10)");
            SetPlaceholder(txtAsistencia, "Asistencia (0-10)");
        }

        private void SoloNumeroConDecimal(object? s, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') e.Handled = true;
            var tb = s as TextBox;
            if (e.KeyChar == '.' && tb!.Text.Contains(".")) e.Handled = true;
        }

        private async void frmRegistrarNotaCmd_Load(object sender, EventArgs e)
        {
            _entidad = await _uow.Estudiantes.GetByIdAsync(_id);
            if (_entidad == null) { DialogResult = DialogResult.Cancel; Close(); return; }
            txtCodigo.Text = _entidad.Codigo; txtCodigo.ForeColor = Color.Black;
            txtNombre.Text = _entidad.Nombre; txtNombre.ForeColor = Color.Black;
            txtLaboratorio.Text = _entidad.Laboratorio.ToString("0.##"); txtLaboratorio.ForeColor = Color.Black;
            txtParcial.Text = _entidad.Parcial.ToString("0.##"); txtParcial.ForeColor = Color.Black;
            txtAsistencia.Text = _entidad.Asistencia.ToString("0.##"); txtAsistencia.ForeColor = Color.Black;
        }

        private bool Validar(out decimal lab, out decimal parc, out decimal asis)
        {
            lab = parc = asis = 0;
            if (IsEmptyOrPlaceholder(txtNombre) ||
                IsEmptyOrPlaceholder(txtCodigo) ||
                IsEmptyOrPlaceholder(txtLaboratorio) ||
                IsEmptyOrPlaceholder(txtParcial) ||
                IsEmptyOrPlaceholder(txtAsistencia)) return false;

            var ok = decimal.TryParse(txtLaboratorio.Text, out lab) &&
                     decimal.TryParse(txtParcial.Text, out parc) &&
                     decimal.TryParse(txtAsistencia.Text, out asis);
            if (!ok) return false;
            if (lab < 0 || lab > 10 || parc < 0 || parc > 10 || asis < 0 || asis > 10) return false;
            return true;
        }

        // Placeholder helpers
        private void SetPlaceholder(TextBox tb, string placeholder)
        {
            tb.Tag = placeholder;
            tb.GotFocus += (s, e) => { if (tb.ForeColor == Color.Gray) { tb.Text = ""; tb.ForeColor = Color.Black; } };
            tb.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = placeholder; tb.ForeColor = Color.Gray; } };
            // initialize
            if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = placeholder; tb.ForeColor = Color.Gray; }
        }

        private bool IsEmptyOrPlaceholder(TextBox tb)
        {
            if (tb == null) return true;
            if (string.IsNullOrWhiteSpace(tb.Text)) return true;
            if (tb.Tag is string ph && tb.Text == ph) return true;
            if (tb.ForeColor == Color.Gray) return true;
            return false;
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_entidad == null) return;
            if (!Validar(out var lab, out var parc, out var asis)) return;

            _entidad.Codigo = txtCodigo.Text.Trim().ToUpperInvariant();
            _entidad.Nombre = txtNombre.Text.Trim().ToUpperInvariant();
            _entidad.Laboratorio = Math.Round(lab, 2);
            _entidad.Parcial = Math.Round(parc, 2);
            _entidad.Asistencia = Math.Round(asis, 2);

            await _uow.Estudiantes.UpdateAsync(_entidad);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
