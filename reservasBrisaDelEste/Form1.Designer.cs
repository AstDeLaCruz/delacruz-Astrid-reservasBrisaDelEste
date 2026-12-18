namespace reservasBrisaDelEste
{
    partial class frmReservas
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtHuesped = new TextBox();
            txtHabitacion = new TextBox();
            txtNoches = new TextBox();
            txtTelefono = new TextBox();
            label6 = new Label();
            lblImporte = new Label();
            label8 = new Label();
            lblItbis = new Label();
            label10 = new Label();
            lblTotal = new Label();
            lblContador = new Label();
            btnRegistrar = new Button();
            btnSalir = new Button();
            btnNuevaReserva = new Button();
            lblAcumulado = new Label();
            cboTipo = new ComboBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 51);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Huesped:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 93);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 1;
            label2.Text = "Habitacion:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(202, 93);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 2;
            label3.Text = "Tipo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(385, 93);
            label4.Name = "label4";
            label4.Size = new Size(50, 15);
            label4.TabIndex = 3;
            label4.Text = "Noches:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(325, 51);
            label5.Name = "label5";
            label5.Size = new Size(56, 15);
            label5.TabIndex = 4;
            label5.Text = "Telefono:";
            // 
            // txtHuesped
            // 
            txtHuesped.Location = new Point(75, 48);
            txtHuesped.Name = "txtHuesped";
            txtHuesped.Size = new Size(227, 23);
            txtHuesped.TabIndex = 5;
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(86, 90);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(94, 23);
            txtHabitacion.TabIndex = 6;
            // 
            // txtNoches
            // 
            txtNoches.Location = new Point(441, 90);
            txtNoches.Name = "txtNoches";
            txtNoches.Size = new Size(69, 23);
            txtNoches.TabIndex = 8;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(385, 48);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(157, 23);
            txtTelefono.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.Location = new Point(12, 154);
            label6.Name = "label6";
            label6.Size = new Size(56, 15);
            label6.TabIndex = 10;
            label6.Text = "Importe:";
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblImporte.Location = new Point(75, 154);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(0, 15);
            lblImporte.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.Location = new Point(202, 154);
            label8.Name = "label8";
            label8.Size = new Size(40, 15);
            label8.TabIndex = 12;
            label8.Text = "ITBIS:";
            // 
            // lblItbis
            // 
            lblItbis.AutoSize = true;
            lblItbis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblItbis.Location = new Point(248, 154);
            lblItbis.Name = "lblItbis";
            lblItbis.Size = new Size(0, 15);
            lblItbis.TabIndex = 13;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label10.Location = new Point(385, 154);
            label10.Name = "label10";
            label10.Size = new Size(37, 15);
            label10.TabIndex = 14;
            label10.Text = "Total:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.Location = new Point(447, 154);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 15);
            lblTotal.TabIndex = 15;
            // 
            // lblContador
            // 
            lblContador.AutoSize = true;
            lblContador.Location = new Point(12, 213);
            lblContador.Name = "lblContador";
            lblContador.Size = new Size(55, 15);
            lblContador.TabIndex = 16;
            lblContador.Text = "Reservas:";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(24, 279);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(115, 23);
            btnRegistrar.TabIndex = 17;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(467, 279);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 18;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnNuevaReserva
            // 
            btnNuevaReserva.Location = new Point(167, 279);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Size = new Size(135, 23);
            btnNuevaReserva.TabIndex = 19;
            btnNuevaReserva.Text = "Nueva reserva";
            btnNuevaReserva.UseVisualStyleBackColor = true;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            // 
            // lblAcumulado
            // 
            lblAcumulado.AutoSize = true;
            lblAcumulado.BackColor = Color.Transparent;
            lblAcumulado.Location = new Point(193, 213);
            lblAcumulado.Name = "lblAcumulado";
            lblAcumulado.Size = new Size(54, 15);
            lblAcumulado.TabIndex = 20;
            lblAcumulado.Text = "Ingresos:";
            // 
            // cboTipo
            // 
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(242, 90);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(121, 23);
            cboTipo.TabIndex = 21;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmReservas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(cboTipo);
            Controls.Add(lblAcumulado);
            Controls.Add(btnNuevaReserva);
            Controls.Add(btnSalir);
            Controls.Add(btnRegistrar);
            Controls.Add(lblContador);
            Controls.Add(lblTotal);
            Controls.Add(label10);
            Controls.Add(lblItbis);
            Controls.Add(label8);
            Controls.Add(lblImporte);
            Controls.Add(label6);
            Controls.Add(txtTelefono);
            Controls.Add(txtNoches);
            Controls.Add(txtHabitacion);
            Controls.Add(txtHuesped);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "frmReservas";
            Text = "Hotel Brisas del Este - Reservas";
            Load += frmReservas_Load;
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtHuesped;
        private TextBox txtHabitacion;
        private TextBox txtNoches;
        private TextBox txtTelefono;
        private Label label6;
        private Label lblImporte;
        private Label label8;
        private Label lblItbis;
        private Label label10;
        private Label lblTotal;
        private Label lblContador;
        private Button btnRegistrar;
        private Button btnSalir;
        private Button btnNuevaReserva;
        private Label lblAcumulado;
        private ComboBox cboTipo;
        private ErrorProvider errorProvider1;
    }
}
