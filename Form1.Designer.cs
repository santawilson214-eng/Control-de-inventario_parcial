namespace Control_de_inventario
{
    partial class form1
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
            txtCodigo = new TextBox();
            label2 = new Label();
            txtCosto = new TextBox();
            label3 = new Label();
            txtProducto = new TextBox();
            txtExistencia = new TextBox();
            lblExistenciaActual = new Label();
            label5 = new Label();
            txtMinimo = new TextBox();
            txtMovimiento = new TextBox();
            label6 = new Label();
            label8 = new Label();
            lblValorInventario = new Label();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevo = new Button();
            btnSalir = new Button();
            errorProvider1 = new ErrorProvider(components);
            rbtEntrada = new RadioButton();
            rbtSalida = new RadioButton();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 30);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 0;
            label1.Text = "Codigo:";
            // 
            // txtCodigo
            // 
            txtCodigo.Location = new Point(79, 30);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(125, 27);
            txtCodigo.TabIndex = 1;
            txtCodigo.TextChanged += txtCodigo_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 80);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 2;
            label2.Text = "Costo:";
            // 
            // txtCosto
            // 
            txtCosto.Location = new Point(79, 80);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(125, 27);
            txtCosto.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(236, 37);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 4;
            label3.Text = "Producto:";
            // 
            // txtProducto
            // 
            txtProducto.Location = new Point(314, 37);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(125, 27);
            txtProducto.TabIndex = 5;
            // 
            // txtExistencia
            // 
            txtExistencia.Location = new Point(314, 89);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(92, 27);
            txtExistencia.TabIndex = 6;
            // 
            // lblExistenciaActual
            // 
            lblExistenciaActual.AutoSize = true;
            lblExistenciaActual.Location = new Point(231, 92);
            lblExistenciaActual.Name = "lblExistenciaActual";
            lblExistenciaActual.Size = new Size(77, 20);
            lblExistenciaActual.TabIndex = 7;
            lblExistenciaActual.Text = "Existencia:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(436, 96);
            label5.Name = "label5";
            label5.Size = new Size(63, 20);
            label5.TabIndex = 8;
            label5.Text = "Minimo:";
            // 
            // txtMinimo
            // 
            txtMinimo.Location = new Point(505, 93);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(82, 27);
            txtMinimo.TabIndex = 9;
            // 
            // txtMovimiento
            // 
            txtMovimiento.Location = new Point(131, 158);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(73, 27);
            txtMovimiento.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(33, 158);
            label6.Name = "label6";
            label6.Size = new Size(92, 20);
            label6.TabIndex = 11;
            label6.Text = "Movimiento:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = SystemColors.Control;
            label8.FlatStyle = FlatStyle.System;
            label8.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(40, 230);
            label8.Name = "label8";
            label8.Size = new Size(164, 25);
            label8.TabIndex = 13;
            label8.Text = "Existencia actual: ";
            // 
            // lblValorInventario
            // 
            lblValorInventario.AutoSize = true;
            lblValorInventario.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblValorInventario.Location = new Point(215, 230);
            lblValorInventario.Name = "lblValorInventario";
            lblValorInventario.Size = new Size(224, 25);
            lblValorInventario.TabIndex = 14;
            lblValorInventario.Text = "Valor del inventario: RD$";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(42, 304);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(134, 44);
            btnRegistrar.TabIndex = 15;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // btnAplicar
            // 
            btnAplicar.Location = new Point(215, 304);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(125, 44);
            btnAplicar.TabIndex = 16;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;
            btnAplicar.Click += btnAplicar_Click;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(374, 304);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(125, 44);
            btnNuevo.TabIndex = 17;
            btnNuevo.Text = "Nuevo Producto";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(636, 304);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(125, 44);
            btnSalir.TabIndex = 18;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // rbtEntrada
            // 
            rbtEntrada.AutoSize = true;
            rbtEntrada.Location = new Point(223, 161);
            rbtEntrada.Name = "rbtEntrada";
            rbtEntrada.Size = new Size(81, 24);
            rbtEntrada.TabIndex = 19;
            rbtEntrada.TabStop = true;
            rbtEntrada.Text = "entrada";
            rbtEntrada.UseVisualStyleBackColor = true;
            // 
            // rbtSalida
            // 
            rbtSalida.AutoSize = true;
            rbtSalida.Location = new Point(310, 161);
            rbtSalida.Name = "rbtSalida";
            rbtSalida.Size = new Size(71, 24);
            rbtSalida.TabIndex = 20;
            rbtSalida.TabStop = true;
            rbtSalida.Text = "Salida";
            rbtSalida.UseVisualStyleBackColor = true;
            // 
            // form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 373);
            Controls.Add(rbtSalida);
            Controls.Add(rbtEntrada);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevo);
            Controls.Add(btnAplicar);
            Controls.Add(btnRegistrar);
            Controls.Add(lblValorInventario);
            Controls.Add(label8);
            Controls.Add(label6);
            Controls.Add(txtMovimiento);
            Controls.Add(txtMinimo);
            Controls.Add(label5);
            Controls.Add(lblExistenciaActual);
            Controls.Add(txtExistencia);
            Controls.Add(txtProducto);
            Controls.Add(label3);
            Controls.Add(txtCosto);
            Controls.Add(label2);
            Controls.Add(txtCodigo);
            Controls.Add(label1);
            Name = "form1";
            Text = "Almacen la economica - inventario";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCodigo;
        private Label label2;
        private TextBox txtCosto;
        private Label label3;
        private TextBox txtProducto;
        private TextBox txtExistencia;
        private Label lblExistenciaActual;
        private Label label5;
        private TextBox txtMinimo;
        private TextBox txtMovimiento;
        private Label label6;
        private Label label8;
        private Label lblValorInventario;
        private Button btnRegistrar;
        private Button btnAplicar;
        private Button btnNuevo;
        private Button btnSalir;
        private ErrorProvider errorProvider1;
        private RadioButton rbtEntrada;
        private RadioButton rbtSalida;
    }
}
