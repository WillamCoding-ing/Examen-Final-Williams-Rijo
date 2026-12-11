namespace ExamenFinal
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblPonerHuesped = new Label();
            lblPonerHabitacion = new Label();
            lblPonerTipo = new Label();
            lblPonerTelefono = new Label();
            lblPonerNoches = new Label();
            txtHuesped = new TextBox();
            txtHabitacion = new TextBox();
            cboTipo = new ComboBox();
            txtTelefono = new TextBox();
            txtNoches = new TextBox();
            btnRegistrar = new Button();
            btnNuevaReserva = new Button();
            btnSalir = new Button();
            lblPonerImporte = new Label();
            lblPonerReservas = new Label();
            lblImporte = new Label();
            lblReservas = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // lblPonerHuesped
            // 
            lblPonerHuesped.AutoSize = true;
            lblPonerHuesped.Font = new Font("Segoe UI", 9.75F);
            lblPonerHuesped.Location = new Point(38, 37);
            lblPonerHuesped.Name = "lblPonerHuesped";
            lblPonerHuesped.Size = new Size(63, 17);
            lblPonerHuesped.TabIndex = 0;
            lblPonerHuesped.Text = "Huésped:";
            // 
            // lblPonerHabitacion
            // 
            lblPonerHabitacion.AutoSize = true;
            lblPonerHabitacion.Font = new Font("Segoe UI", 9.75F);
            lblPonerHabitacion.Location = new Point(38, 84);
            lblPonerHabitacion.Name = "lblPonerHabitacion";
            lblPonerHabitacion.Size = new Size(73, 17);
            lblPonerHabitacion.TabIndex = 1;
            lblPonerHabitacion.Text = "Habitación:";
            // 
            // lblPonerTipo
            // 
            lblPonerTipo.AutoSize = true;
            lblPonerTipo.Font = new Font("Segoe UI", 9.75F);
            lblPonerTipo.Location = new Point(265, 84);
            lblPonerTipo.Name = "lblPonerTipo";
            lblPonerTipo.Size = new Size(37, 17);
            lblPonerTipo.TabIndex = 2;
            lblPonerTipo.Text = "Tipo:";
            // 
            // lblPonerTelefono
            // 
            lblPonerTelefono.AutoSize = true;
            lblPonerTelefono.Font = new Font("Segoe UI", 9.75F);
            lblPonerTelefono.Location = new Point(448, 37);
            lblPonerTelefono.Name = "lblPonerTelefono";
            lblPonerTelefono.Size = new Size(61, 17);
            lblPonerTelefono.TabIndex = 3;
            lblPonerTelefono.Text = "Teléfono:";
            // 
            // lblPonerNoches
            // 
            lblPonerNoches.AutoSize = true;
            lblPonerNoches.Font = new Font("Segoe UI", 9.75F);
            lblPonerNoches.Location = new Point(488, 85);
            lblPonerNoches.Name = "lblPonerNoches";
            lblPonerNoches.Size = new Size(55, 17);
            lblPonerNoches.TabIndex = 4;
            lblPonerNoches.Text = "Noches:";
            lblPonerNoches.Click += lblPonerNoches_Click_1;
            // 
            // txtHuesped
            // 
            txtHuesped.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHuesped.Location = new Point(107, 36);
            txtHuesped.Name = "txtHuesped";
            txtHuesped.Size = new Size(289, 23);
            txtHuesped.TabIndex = 5;
            txtHuesped.TextChanged += txtHuesped_TextChanged;
            // 
            // txtHabitacion
            // 
            txtHabitacion.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHabitacion.Location = new Point(130, 83);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(100, 23);
            txtHabitacion.TabIndex = 6;
            txtHabitacion.TextChanged += txtHabitacion_TextChanged;
            // 
            // cboTipo
            // 
            cboTipo.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboTipo.FormattingEnabled = true;
            cboTipo.Items.AddRange(new object[] { "Sencilla", "Doble", "Suite" });
            cboTipo.Location = new Point(308, 84);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(150, 23);
            cboTipo.TabIndex = 7;
            cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;
            // 
            // txtTelefono
            // 
            txtTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTelefono.Location = new Point(515, 36);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(172, 23);
            txtTelefono.TabIndex = 8;
            txtTelefono.TextChanged += txtTelefono_TextChanged;
            // 
            // txtNoches
            // 
            txtNoches.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNoches.Location = new Point(549, 84);
            txtNoches.Name = "txtNoches";
            txtNoches.Size = new Size(76, 23);
            txtNoches.TabIndex = 9;
            txtNoches.TextChanged += txtNoches_TextChanged;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI", 9F);
            btnRegistrar.Location = new Point(14, 192);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(123, 30);
            btnRegistrar.TabIndex = 10;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnNuevaReserva
            // 
            btnNuevaReserva.Font = new Font("Segoe UI", 9F);
            btnNuevaReserva.Location = new Point(157, 192);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Size = new Size(133, 30);
            btnNuevaReserva.TabIndex = 11;
            btnNuevaReserva.Text = "Nueva Reserva";
            btnNuevaReserva.UseVisualStyleBackColor = true;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 9F);
            btnSalir.Location = new Point(310, 192);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(101, 30);
            btnSalir.TabIndex = 12;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // lblPonerImporte
            // 
            lblPonerImporte.AutoSize = true;
            lblPonerImporte.Location = new Point(50, 129);
            lblPonerImporte.Name = "lblPonerImporte";
            lblPonerImporte.Size = new Size(56, 15);
            lblPonerImporte.TabIndex = 13;
            lblPonerImporte.Text = "Importe:";
            lblPonerImporte.Click += lblPonerImporte_Click;
            // 
            // lblPonerReservas
            // 
            lblPonerReservas.AutoSize = true;
            lblPonerReservas.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPonerReservas.Location = new Point(51, 159);
            lblPonerReservas.Name = "lblPonerReservas";
            lblPonerReservas.Size = new Size(55, 15);
            lblPonerReservas.TabIndex = 14;
            lblPonerReservas.Text = "Reservas:";
            lblPonerReservas.Click += lblPonerReservas_Click;
            // 
            // lblImporte
            // 
            lblImporte.BorderStyle = BorderStyle.FixedSingle;
            lblImporte.Location = new Point(107, 128);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(386, 24);
            lblImporte.TabIndex = 15;
            lblImporte.Click += lblImporte_Click;
            // 
            // lblReservas
            // 
            lblReservas.BorderStyle = BorderStyle.FixedSingle;
            lblReservas.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReservas.Location = new Point(107, 159);
            lblReservas.Name = "lblReservas";
            lblReservas.Size = new Size(195, 22);
            lblReservas.TabIndex = 16;
            lblReservas.Click += lblReservas_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 270);
            Controls.Add(lblReservas);
            Controls.Add(lblImporte);
            Controls.Add(lblPonerReservas);
            Controls.Add(lblPonerImporte);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevaReserva);
            Controls.Add(btnRegistrar);
            Controls.Add(txtNoches);
            Controls.Add(txtTelefono);
            Controls.Add(cboTipo);
            Controls.Add(txtHabitacion);
            Controls.Add(txtHuesped);
            Controls.Add(lblPonerNoches);
            Controls.Add(lblPonerTelefono);
            Controls.Add(lblPonerTipo);
            Controls.Add(lblPonerHabitacion);
            Controls.Add(lblPonerHuesped);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Name = "Form1";
            Text = "Hotel Brisas del Este - Reservas";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPonerHuesped;
        private Label lblPonerHabitacion;
        private Label lblPonerTipo;
        private Label lblPonerTelefono;
        private Label lblPonerNoches;
        private TextBox txtHuesped;
        private TextBox txtHabitacion;
        private ComboBox cboTipo;
        private TextBox txtTelefono;
        private TextBox txtNoches;
        private Button btnRegistrar;
        private Button btnNuevaReserva;
        private Button btnSalir;
        private Label lblPonerImporte;
        private Label lblPonerReservas;
        private Label lblImporte;
        private Label lblReservas;
        private ErrorProvider errorProvider1;
    }
}
