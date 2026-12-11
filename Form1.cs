namespace ExamenFinal

{
    public partial class Form1 : Form

    {
        const decimal tipo_sencilla = 2000m;

        const decimal tipo_doble = 3200m;

        const decimal tipo_suite = 5500m;

        const decimal ITBIS = 0.18m;
        const decimal descuento_5noches = 0.10m;
        int totalReservas = 0;
        decimal totalIngresos = 0m;

        public Form1()

        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (cboTipo.Items.Count == 0)
            {
                cboTipo.Items.Add("Sencilla");
                cboTipo.Items.Add("Doble");
                cboTipo.Items.Add("Suite");
            }
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            lblReservas.Text = "0 Ingresos: RD$ 0.00";
        }

        private void lblPonerNoches_Click(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click(object sender, EventArgs e)

        {
            errorProvider1.Clear();
            bool hayErrores = false;

            if (string.IsNullOrEmpty(txtHuesped.Text) || !txtHuesped.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                errorProvider1.SetError(txtHuesped, "Por favor, inserta un nombre!!");
                hayErrores = true;
            }
            string telefono = txtTelefono.Text.Trim().Replace("-", "");

            if (telefono.Length != 10 || !telefono.All(char.IsDigit))
            {
                errorProvider1.SetError(txtTelefono, "Por favor, inserta 10 numeros!!");
                hayErrores = true;
            }
            if (!int.TryParse(txtHabitacion.Text.Trim(), out int numero) || numero < 101 || numero > 120)
            {
                errorProvider1.SetError(txtHabitacion, "Por favor, inserta un numero que este entre 101 y 120!!");
                hayErrores = true;
            }

            if (cboTipo.SelectedIndex == -1)
            {
                errorProvider1.SetError(cboTipo, "Por favor, selecciona alguna opcion!!");
                hayErrores = true;
            }
            if (!int.TryParse(txtNoches.Text.Trim(), out int noches) || noches < 1 || noches > 30)
            {
                errorProvider1.SetError(txtNoches, "Por favor, inserta una cantidad de noches entre 1 y 30!!");
                hayErrores = true;
            }

            if (hayErrores)
            {
                MessageBox.Show("Hay campos inválidos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (noches > 15)
            {
                DialogResult resp = MessageBox.Show("Estadía de más de 15 noches requiere confirmación de gerencia. ¿Desea continuar?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resp == DialogResult.No)
                {
                    return;
                }
            }

            DialogResult confirmar = MessageBox.Show("¿Desea confirmar la reserva?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmar == DialogResult.No)
            {
                return;
            }

            decimal tarifa = 0m;
            string tipoSeleccionado = cboTipo.SelectedItem.ToString();

            if (tipoSeleccionado == "Sencilla")
            {
                tarifa = tipo_sencilla;
            }
            else if (tipoSeleccionado == "Doble")
            {
                tarifa = tipo_doble;
            }
            else if (tipoSeleccionado == "Suite")
            {
                tarifa = tipo_suite;
            }
            decimal importe = tarifa * noches;

            if (noches >= 5)
            {
                decimal descuento = importe * descuento_5noches;
                importe = importe - descuento;
            }

            decimal montoItbis = importe * ITBIS;
            decimal total = importe + montoItbis;

            totalReservas++;
            totalIngresos += total;

            lblImporte.Text = $"RD$ {importe:N2} ITBIS: RD$ {montoItbis:N2} Total: RD$ {total:N2}";
            lblReservas.Text = $"{totalReservas} Ingresos: RD$ {totalIngresos:N2}";

            btnRegistrar.Enabled = false;

            MessageBox.Show($"Reserva registrada.\nHabitación: {numero}\nTotal: RD$ {total:N2}", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            cboTipo.SelectedIndex = -1;
            txtNoches.Clear();
            lblImporte.Text = "";

            btnRegistrar.Enabled = true;
            txtHuesped.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult salir = MessageBox.Show("¿Desea salir de la aplicación?", "Salir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (salir == DialogResult.Yes)
            {
                Close();
            }
        }

        private void lblImporte_Click(object sender, EventArgs e)
        {

        }

        private void lblReservas_Click(object sender, EventArgs e)
        {

        }
        private void txtHuesped_TextChanged(object sender, EventArgs e)
        {

        }
        private void txtHabitacion_TextChanged(object sender, EventArgs e)
        {

        }

        private void cboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void txtNoches_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblPonerImporte_Click(object sender, EventArgs e)
        {

        }

        private void lblPonerReservas_Click(object sender, EventArgs e)
        {

        }

        private void lblPonerNoches_Click_1(object sender, EventArgs e)
        {

        }
    }

}