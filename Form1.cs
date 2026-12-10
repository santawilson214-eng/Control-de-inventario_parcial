using System;
using System.Linq;
using System.Windows.Forms;

namespace Control_de_inventario
{
    public partial class form1 : Form
    {
        private bool productoRegistrado = false;
        private decimal costoActual = 0m;
        private int existenciaActual = 0;
        private int minimoActual = 0;

        public form1()
        {
            InitializeComponent();
            rbtEntrada.Checked = true;
        }

        private void EstablecerCamposBaseHabilitados(bool habilitado)
        {
            txtCodigo.Enabled = habilitado;
            txtProducto.Enabled = habilitado;
            txtCosto.Enabled = habilitado;
            txtExistencia.Enabled = habilitado;
            txtMinimo.Enabled = habilitado;
        }

        private void ActualizarResumen()
        {
            decimal valorInventario = existenciaActual * costoActual;
            lblExistenciaActual.Text = $"Existencia actual: {existenciaActual}";
            lblValorInventario.Text = $"Valor del inventario: RD${valorInventario:N2}";
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool hayError = false;

            string codigo = txtCodigo.Text.Trim();
            if (codigo.Length != 3 || !codigo.All(char.IsDigit))
            {
                errorProvider1.SetError(txtCodigo, "Debe tener 3 dígitos.");
                hayError = true;
            }

            if (string.IsNullOrWhiteSpace(txtProducto.Text))
            {
                errorProvider1.SetError(txtProducto, "No puede estar vacío.");
                hayError = true;
            }

            if (!decimal.TryParse(txtCosto.Text.Trim(), out decimal costo) || costo <= 0m)
            {
                errorProvider1.SetError(txtCosto, "Debe ser un decimal mayor que 0.");
                hayError = true;
            }

            if (!int.TryParse(txtExistencia.Text.Trim(), out int existencia) || existencia < 0)
            {
                errorProvider1.SetError(txtExistencia, "Debe ser un entero de 0 en adelante.");
            }

            if (!int.TryParse(txtMinimo.Text.Trim(), out int minimo) || minimo <= 0)
            {
                errorProvider1.SetError(txtMinimo, "Debe ser un entero mayor que 0.");
                hayError = true;
            }

            if (hayError)
            {
                MessageBox.Show("Hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            costoActual = costo;
            existenciaActual = existencia;
            minimoActual = minimo;
            productoRegistrado = true;

            EstablecerCamposBaseHabilitados(false);
            ActualizarResumen();

            MessageBox.Show("Producto registrado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (existenciaActual <= minimoActual)
            {
                MessageBox.Show("El producto está por reponer (existencia menor o igual al mínimo).",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            if (!productoRegistrado)
            {
                MessageBox.Show("Debe registrar un producto antes de aplicar un movimiento.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtMovimiento.Text.Trim(), out int movimiento) || movimiento <= 0)
            {
                errorProvider1.SetError(txtMovimiento, "Debe ser un entero mayor que 0.");
                MessageBox.Show("Hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (rbtSalida.Checked)
            {
                if (movimiento > existenciaActual)
                {
                    errorProvider1.SetError(txtMovimiento, "La salida no puede superar la existencia.");
                    MessageBox.Show("Hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult confirmarSalida = MessageBox.Show(
                    $"¿Confirma aplicar una salida de {movimiento} unidades?",
                    "Confirmar salida",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmarSalida == DialogResult.No)
                    return;

                existenciaActual -= movimiento;
            }
            else if (rbtEntrada.Checked)
            {
                existenciaActual += movimiento;
            }
            else
            {
                MessageBox.Show("Hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ActualizarResumen();
            txtMovimiento.Clear();

            MessageBox.Show("Movimiento aplicado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

            if (existenciaActual <= minimoActual)
            {
                MessageBox.Show("Existencia menor o igual al mínimo: se debe reponer el producto.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();

            txtCodigo.Clear();
            txtProducto.Clear();
            txtCosto.Clear();
            txtExistencia.Clear();
            txtMinimo.Clear();
            txtMovimiento.Clear();

            productoRegistrado = false;
            costoActual = 0m;
            existenciaActual = 0;
            minimoActual = 0;

            rbtEntrada.Checked = true;
            EstablecerCamposBaseHabilitados(true);

            lblExistenciaActual.Text = "Existencia actual:";
            lblValorInventario.Text = "Valor del inventario: RD$";
            txtCodigo.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult confirmarSalir = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmarSalir == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }
    }
}



