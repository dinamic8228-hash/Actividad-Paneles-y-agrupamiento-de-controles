using System;
using System.Windows.Forms;

namespace GimnasioFitZona
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Plan_CheckedChanged(object sender, EventArgs e)
        {
            // Servicios solo se activa cuando ya se eligio un plan
            if (rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked)
            {
                grpServicios.Enabled = true;
            }
            else
            {
                grpServicios.Enabled = false;
            }
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Escriba el nombre del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Escriba el teléfono del cliente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rbBasico.Checked == false && rbEstandar.Checked == false && rbPremium.Checked == false)
            {
                MessageBox.Show("Seleccione un plan.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rbEfectivo.Checked == false && rbTarjeta.Checked == false && rbTransferencia.Checked == false)
            {
                MessageBox.Show("Seleccione una forma de pago.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double precioPlan = 0;

            if (rbBasico.Checked)
            {
                precioPlan = 1200;
            }
            if (rbEstandar.Checked)
            {
                precioPlan = 1800;
            }
            if (rbPremium.Checked)
            {
                precioPlan = 2500;
            }

            double servicios = 0;

            if (chkEntrenador.Checked)
            {
                servicios = servicios + 1000;
            }
            if (chkCasillero.Checked)
            {
                servicios = servicios + 300;
            }
            if (chkSpinning.Checked)
            {
                servicios = servicios + 500;
            }

            double subtotal = precioPlan + servicios;
            double descuento = 0;
            double recargo = 0;

            if (rbEfectivo.Checked)
            {
                descuento = subtotal * 0.05;
            }
            if (rbTarjeta.Checked)
            {
                recargo = subtotal * 0.03;
            }

            double total = subtotal - descuento + recargo;

            lblSubtotal.Text = "Subtotal: RD$ " + subtotal.ToString("N2");
            lblDescuento.Text = "Descuento: RD$ " + descuento.ToString("N2");
            lblRecargo.Text = "Recargo: RD$ " + recargo.ToString("N2");
            lblTotal.Text = "Total: RD$ " + total.ToString("N2");

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = 14;

            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;

            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;

            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;

            grpServicios.Enabled = false;
            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Seguro que desea salir?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
