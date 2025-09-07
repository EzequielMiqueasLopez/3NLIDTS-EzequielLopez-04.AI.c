using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_EzequielLopez_04.c
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Enlazar eventos
            tbnombre.TextChanged += ValidarNombre;
            tbapellidos.TextChanged += ValidarApellidos;
            tbedad.TextChanged += ValidarEdad;
            tbestatura.TextChanged += ValidarEstatura;
            tbtelefono.Leave += ValidarTelefono;

            dgvRegistros.CellDoubleClick += dgvRegistros_CellDoubleClick;
            btnEliminarRegistro.Click += btnEliminarRegistro_Click;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            if (dgvRegistros.Columns.Count == 0)
            {
                dgvRegistros.Columns.Add("Nombre", "Nombre");
                dgvRegistros.Columns.Add("Apellidos", "Apellidos");
                dgvRegistros.Columns.Add("Edad", "Edad");
                dgvRegistros.Columns.Add("Estatura", "Estatura");
                dgvRegistros.Columns.Add("Telefono", "Teléfono");
                dgvRegistros.Columns.Add("Genero", "Género");
            }

            dgvRegistros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRegistros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRegistros.MultiSelect = false;
            dgvRegistros.AllowUserToAddRows = false;
        }
        private void ValidarNombre(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Ingrese un nombre válido (solo letras y espacios).",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }

        private void ValidarApellidos(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!EsTextoValido(textBox.Text))
            {
                MessageBox.Show("Ingrese apellidos válidos (solo letras y espacios).",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox.Clear();
            }
        }

        private void ValidarEdad(object sender, EventArgs e)
        {
            if (!int.TryParse(tbedad.Text, out int edad) || edad <= 0 || edad > 120)
            {
                MessageBox.Show("Ingrese una edad válida (número entre 1 y 120).",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbedad.Clear();
            }
        }

        private void ValidarEstatura(object sender, EventArgs e)
        {
            if (!double.TryParse(tbestatura.Text, out double estatura) || estatura <= 0 || estatura > 3.0)
            {
                MessageBox.Show("Ingrese una estatura válida en metros (ejemplo: 1.75).",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbestatura.Clear();
            }
        }

        private void ValidarTelefono(object sender, EventArgs e)
        {
            if (!Regex.IsMatch(tbtelefono.Text, @"^\d{8,15}$"))
            {
                MessageBox.Show("Ingrese un teléfono válido (8 a 15 dígitos).",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                tbtelefono.Clear();
            }
        }

        private bool EsTextoValido(string valor)
        {
            return Regex.IsMatch(valor, @"^[a-zA-Z\s]+$");
        }

        // Validación central antes de agregar a tabla
        private bool ValidarEntradas()
        {
            if (string.IsNullOrWhiteSpace(tbnombre.Text))
            {
                MessageBox.Show("El campo Nombre no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbnombre.Focus(); return false;
            }
            if (string.IsNullOrWhiteSpace(tbapellidos.Text))
            {
                MessageBox.Show("El campo Apellidos no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbapellidos.Focus(); return false;
            }
            if (!int.TryParse(tbedad.Text, out int edad) || edad <= 0 || edad > 120)
            {
                MessageBox.Show("Ingrese una edad válida (1 - 120).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbedad.Focus(); return false;
            }
            if (!double.TryParse(tbestatura.Text, out double estatura) || estatura <= 0 || estatura > 3.0)
            {
                MessageBox.Show("Ingrese una estatura válida (ej: 1.75).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbestatura.Focus(); return false;
            }
            if (!Regex.IsMatch(tbtelefono.Text.Trim(), @"^\d{8,15}$"))
            {
                MessageBox.Show("Ingrese un teléfono válido (8 a 15 dígitos).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbtelefono.Focus(); return false;
            }
            if (!rdbhombre.Checked && !rdbmujer.Checked)
            {
                MessageBox.Show("Seleccione un género.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ------------------ BOTONES ------------------

        private void btngenerar_Click(object sender, EventArgs e)
        {
            if (!ValidarEntradas()) return;

            string genero = rdbhombre.Checked ? "Masculino" : "Femenino";

            // Agregar fila a DataGridView
            dgvRegistros.Rows.Add(
                tbnombre.Text.Trim(),
                tbapellidos.Text.Trim(),
                tbedad.Text.Trim(),
                tbestatura.Text.Trim(),
                tbtelefono.Text.Trim(),
                genero
            );

            // Mostrar resumen
            string datos = $"Nombre: {tbnombre.Text}\r\nApellidos: {tbapellidos.Text}\r\nEdad: {tbedad.Text}\r\nEstatura: {tbestatura.Text}\r\nTeléfono: {tbtelefono.Text}\r\nGénero: {genero}";
            MessageBox.Show(datos, "Valores registrados", MessageBoxButtons.OK, MessageBoxIcon.Information);

            LimpiarCampos();
        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnEliminarRegistro_Click(object sender, EventArgs e)
        {
            if (dgvRegistros.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un registro para eliminar.", "Eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("¿Desea eliminar el registro seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvRegistros.Rows.RemoveAt(dgvRegistros.SelectedRows[0].Index);
            }
        }

        // ------------------ EVENTOS EXTRA ------------------

        private void dgvRegistros_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvRegistros.Rows[e.RowIndex];
            tbnombre.Text = row.Cells["Nombre"].Value?.ToString();
            tbapellidos.Text = row.Cells["Apellidos"].Value?.ToString();
            tbedad.Text = row.Cells["Edad"].Value?.ToString();
            tbestatura.Text = row.Cells["Estatura"].Value?.ToString();
            tbtelefono.Text = row.Cells["Telefono"].Value?.ToString();
            string genero = row.Cells["Genero"].Value?.ToString();
            rdbhombre.Checked = genero == "Masculino";
            rdbmujer.Checked = genero == "Femenino";
        }

        private void LimpiarCampos()
        {
            tbnombre.Clear();
            tbapellidos.Clear();
            tbedad.Clear();
            tbestatura.Clear();
            tbtelefono.Clear();
            rdbhombre.Checked = false;
            rdbmujer.Checked = false;
        }

        private void dgvRegistros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}




