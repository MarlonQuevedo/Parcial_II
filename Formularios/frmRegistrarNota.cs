using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using Cliente.Clases;
using Cliente.UoW;

namespace Cliente.Formularios
{
    public partial class frmRegistrarNota : Form
    {
        private readonly UnitOfWork _uow = new UnitOfWork();

        public frmRegistrarNota()
        {
            InitializeComponent();
            txtLaboratorio.KeyPress += SoloNumeroConDecimal;
            txtParcial.KeyPress += SoloNumeroConDecimal;
            txtAsistencia.KeyPress += SoloNumeroConDecimal;
            SetPlaceholder(txtNombre, "Nombre completo");
            SetPlaceholder(txtCodigo, "Código (ej. A123)");
            SetPlaceholder(txtLaboratorio, "Laboratorio (0-10)");
            SetPlaceholder(txtParcial, "Parcial (0-10)");
            SetPlaceholder(txtAsistencia, "Asistencia (0-10)");
            dgvRegistro.ReadOnly = true;
            dgvRegistro.AllowUserToAddRows = false;
            dgvRegistro.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private async void frmRegistrarNota_Load(object sender, EventArgs e)
        {
            LimpiarEntradas();
            try
            {
                await CargarGridAsync();
            }
            catch (Exception ex)
            {
                try
                {
                    var logPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cliente-error.log");
                    var text = $"[{DateTime.UtcNow:u}] Error al cargar formulario: {ex}\r\n";
                    System.IO.File.AppendAllText(logPath, text);
                }
                catch { }
                
                MessageBox.Show(this, 
                    "No se pudo conectar con la base de datos. Verifique que SQL Server esté ejecutándose.\n\nDetalles: " + ex.Message, 
                    "Error de Conexión", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Error);
            }
        }

        private async Task CargarGridAsync()
        {
            var lista = await _uow.Estudiantes.GetAllAsync();
            dgvRegistro.DataSource = lista.ToList();
            dgvRegistro.AutoResizeColumns();
        }

        private void LimpiarEntradas()
        {
            txtNombre.Text = string.Empty;
            txtCodigo.Text = string.Empty;
            txtLaboratorio.Text = string.Empty;
            txtParcial.Text = string.Empty;
            txtAsistencia.Text = string.Empty;
            ShowPlaceholderIfEmpty(txtNombre);
            ShowPlaceholderIfEmpty(txtCodigo);
            ShowPlaceholderIfEmpty(txtLaboratorio);
            ShowPlaceholderIfEmpty(txtParcial);
            ShowPlaceholderIfEmpty(txtAsistencia);
            txtNombre.Focus();
        }

        private void SoloNumeroConDecimal(object? s, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') e.Handled = true;
            var tb = s as TextBox;
            if (e.KeyChar == '.' && tb!.Text.Contains(".")) e.Handled = true;
        }

        private bool ValidarCampos(out decimal lab, out decimal parc, out decimal asis)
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

        private void SoloNumeroConDecimal(object? s, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') e.Handled = true;
            var tb = s as TextBox;
            if (e.KeyChar == '.' && tb!.Text.Contains(".")) e.Handled = true;
        }

        private void SetPlaceholder(TextBox tb, string placeholder)
        {
            tb.Tag = placeholder;
            tb.GotFocus += (s, e) => { if (tb.ForeColor == Color.Gray) { tb.Text = ""; tb.ForeColor = Color.Black; } };
            tb.LostFocus += (s, e) => { if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = placeholder; tb.ForeColor = Color.Gray; } };
            if (string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = placeholder; tb.ForeColor = Color.Gray; }
        }

        private void ShowPlaceholderIfEmpty(TextBox tb)
        {
            if (tb.Tag is string ph && string.IsNullOrWhiteSpace(tb.Text)) { tb.Text = ph; tb.ForeColor = Color.Gray; }
        }

        private bool IsEmptyOrPlaceholder(TextBox tb)
        {
            if (tb == null) return true;
            if (string.IsNullOrWhiteSpace(tb.Text)) return true;
            if (tb.Tag is string ph && tb.Text == ph) return true;
            if (tb.ForeColor == Color.Gray) return true;
            return false;
        }

        private async void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos(out var lab, out var parc, out var asis))
            {
                MessageBox.Show(this, "Por favor complete los campos correctamente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var entidad = new EstudianteNota
            {
                Codigo = txtCodigo.Text.Trim().ToUpperInvariant(),
                Nombre = txtNombre.Text.Trim().ToUpperInvariant(),
                Laboratorio = Math.Round(lab, 2),
                Parcial = Math.Round(parc, 2),
                Asistencia = Math.Round(asis, 2)
            };

            try
            {
                var id = await _uow.Estudiantes.InsertAsync(entidad);
                if (id <= 0)
                {
                    MessageBox.Show(this, "No se pudo insertar el registro (ID devuelto inválido). Revise la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                await CargarGridAsync();
                LimpiarEntradas();
            }
            catch (Exception ex)
            {
                try
                {
                    var logPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "cliente-error.log");
                    var text = $"[{DateTime.UtcNow:u}] Error al insertar: {ex}\r\n";
                    System.IO.File.AppendAllText(logPath, text);
                }
                catch { }
                MessageBox.Show(this, "Ocurrió un error al guardar. Revisa cliente-error.log para más detalles.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvRegistro_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var fila = (EstudianteNota)dgvRegistro.Rows[e.RowIndex].DataBoundItem;
            using var f = new frmRegistrarNotaCmd(fila.Id);
            if (f.ShowDialog(this) == DialogResult.OK) _ = CargarGridAsync();
        }
    }
}
