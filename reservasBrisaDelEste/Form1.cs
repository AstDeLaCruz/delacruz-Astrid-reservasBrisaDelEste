

namespace reservasBrisaDelEste
{
    public partial class frmReservas : Form
    {


        int tarifaSencilla = 2000;
        int tarifaDoble = 3200;
        int tarifaSuite = 5500;
        int contador = 0;
        double acumulador = 0;

        public frmReservas()
        {
            InitializeComponent();

        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool hayError = false;

            string huesped = txtHuesped.Text.Trim();

            if (huesped == "")
            {
                errorProvider1.SetError(txtHuesped, "Escriba el nombre del huesped");
                hayError = true;
            }
            else
            {
                for (int i = 0; i < huesped.Length; i++)
                {
                    if (!char.IsLetter(huesped[i]) && huesped[i] != ' ')
                    {
                        errorProvider1.SetError(txtHuesped, "Solo letras, sin números ni símbolos");
                        hayError = true;
                        break;
                    }
                }
            }

            string telefono = txtTelefono.Text.Replace("-", "");
            bool telefonoInvalido = false;
            if (telefono.Length != 10)
            {
                telefonoInvalido = true;
            }
            else
            {
                for (int i = 0; i < telefono.Length; i++)
                {
                    if (!char.IsDigit(telefono[i]))
                    {
                        telefonoInvalido = true;
                    }
                }
            }
            if (telefonoInvalido)
            {
                errorProvider1.SetError(txtTelefono, "Debe tener 10 dígitos");
                hayError = true;
            }

            int habitacion = 0;
            if (int.TryParse(txtHabitacion.Text, out habitacion) == false || habitacion < 101 || habitacion > 120)
            {
                errorProvider1.SetError(txtHabitacion, "Debe estar entre 101 y 120");
                hayError = true;
            }

            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTipo, "Seleccione un tipo");
                hayError = true;
            }
            int noches = 0;
            if (int.TryParse(txtNoches.Text, out noches) == false || noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches, "Debe ser un número entero entre 1 y 30");
                hayError = true;
            }

            if (hayError == true)
            {
                MessageBox.Show("Hay campos inválidos", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (noches > 15)
            {
                MessageBox.Show("Estadía de más de 15 noches, requiere confirmación de gerencia",
                    "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            int tarifa = 0;
            if (cboTipo.SelectedIndex == 0)
            {
                tarifa = tarifaSencilla;
            }
            else if (cboTipo.SelectedIndex == 1)
            {
                tarifa = tarifaDoble;
            }
            else
            {
                tarifa = tarifaSuite;
            }

            double importe = tarifa * noches;
            if (noches >= 5)
            {
                importe = importe - (importe * 0.10);
            }
            double itbis = importe * 0.18;
            double total = importe + itbis;

            lblImporte.Text = "RD$ " + importe.ToString("N2");
            lblItbis.Text = "RD$ " + itbis.ToString("N2");
            lblTotal.Text = "RD$ " + total.ToString("N2");

            contador = contador + 1;
            acumulador = acumulador + total;
            lblContador.Text = "Reservas: " + contador;
            lblAcumulado.Text = "Ingresos: RD$ " + acumulador.ToString("N2");


            btnRegistrar.Enabled = false;

            MessageBox.Show("Reserva registrada\nHabitación: " + habitacion +
                "\nTotal: RD$ " + total.ToString("N2"), "Información",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void frmReservas_Load(object sender, EventArgs e)
        {
            cboTipo.Items.Add("Sencilla");
            cboTipo.Items.Add("Doble");
            cboTipo.Items.Add("Suite");
        }

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            cboTipo.SelectedIndex = -1;
            txtNoches.Clear();
            lblImporte.Text = "";
            lblItbis.Text = "";
            lblTotal.Text = "";
            errorProvider1.Clear();
            btnRegistrar.Enabled = true;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea confirmar la reserva y salir?",
            "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
