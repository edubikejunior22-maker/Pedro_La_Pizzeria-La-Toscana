namespace Pedro_Pizeria_La_toscana
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            this.pnlEncabezado = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.grpCliente = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.grpTamano = new System.Windows.Forms.GroupBox();
            this.rbPersonal = new System.Windows.Forms.RadioButton();
            this.rbMediana = new System.Windows.Forms.RadioButton();
            this.rbFamiliar = new System.Windows.Forms.RadioButton();
            this.grpExtras = new System.Windows.Forms.GroupBox();
            this.chkQueso = new System.Windows.Forms.CheckBox();
            this.chkPepperoni = new System.Windows.Forms.CheckBox();
            this.chkVegetales = new System.Windows.Forms.CheckBox();
            this.grpEntrega = new System.Windows.Forms.GroupBox();
            this.rbLlevar = new System.Windows.Forms.RadioButton();
            this.rbDomicilio = new System.Windows.Forms.RadioButton();
            this.rbLocal = new System.Windows.Forms.RadioButton();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblSubtotalTxt = new System.Windows.Forms.Label();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDescuentoTxt = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblRecargoTxt = new System.Windows.Forms.Label();
            this.lblRecargo = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.pnlEncabezado.SuspendLayout();
            this.grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.grpTamano.SuspendLayout();
            this.grpExtras.SuspendLayout();
            this.grpEntrega.SuspendLayout();
            this.pnlResumen.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlEncabezado
            //
            this.pnlEncabezado.BackColor = System.Drawing.Color.FromArgb(112, 22, 38);
            this.pnlEncabezado.Controls.Add(this.lblTitulo);
            this.pnlEncabezado.Controls.Add(this.lblSubtitulo);
            this.pnlEncabezado.Location = new System.Drawing.Point(10, 10);
            this.pnlEncabezado.Name = "pnlEncabezado";
            this.pnlEncabezado.Size = new System.Drawing.Size(640, 78);
            this.pnlEncabezado.TabIndex = 0;
            
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(0, 10);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(640, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "PIZZERÍA LA TOSCANA";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.lblSubtitulo.ForeColor = System.Drawing.Color.White;
            this.lblSubtitulo.Location = new System.Drawing.Point(0, 44);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(640, 22);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Registro de pedidos";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            this.grpCliente.Controls.Add(this.lblNombre);
            this.grpCliente.Controls.Add(this.txtNombre);
            this.grpCliente.Controls.Add(this.lblTelefono);
            this.grpCliente.Controls.Add(this.txtTelefono);
            this.grpCliente.Controls.Add(this.lblCantidad);
            this.grpCliente.Controls.Add(this.nudCantidad);
            this.grpCliente.Location = new System.Drawing.Point(10, 100);
            this.grpCliente.Name = "grpCliente";
            this.grpCliente.Size = new System.Drawing.Size(640, 105);
            this.grpCliente.TabIndex = 1;
            this.grpCliente.TabStop = false;
            this.grpCliente.Text = "Datos del pedido";
           
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(15, 33);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(107, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre completo:";
            
            this.txtNombre.Location = new System.Drawing.Point(135, 30);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(485, 23);
            this.txtNombre.TabIndex = 1;
            
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(15, 71);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(58, 15);
            this.lblTelefono.TabIndex = 2;
            this.lblTelefono.Text = "Teléfono:";
            
            this.txtTelefono.Location = new System.Drawing.Point(135, 68);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(200, 23);
            this.txtTelefono.TabIndex = 3;
           
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Location = new System.Drawing.Point(420, 71);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(58, 15);
            this.lblCantidad.TabIndex = 4;
            this.lblCantidad.Text = "Cantidad:";
            
            this.nudCantidad.Location = new System.Drawing.Point(490, 68);
            this.nudCantidad.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.nudCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(70, 23);
            this.nudCantidad.TabIndex = 5;
            this.nudCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            
            
            
            this.grpTamano.Controls.Add(this.rbPersonal);
            this.grpTamano.Controls.Add(this.rbMediana);
            this.grpTamano.Controls.Add(this.rbFamiliar);
            this.grpTamano.Location = new System.Drawing.Point(10, 215);
            this.grpTamano.Name = "grpTamano";
            this.grpTamano.Size = new System.Drawing.Size(200, 125);
            this.grpTamano.TabIndex = 2;
            this.grpTamano.TabStop = false;
            this.grpTamano.Text = "Tamaño";
           
            this.rbPersonal.AutoSize = true;
            this.rbPersonal.Location = new System.Drawing.Point(20, 30);
            this.rbPersonal.Name = "rbPersonal";
            this.rbPersonal.Size = new System.Drawing.Size(70, 19);
            this.rbPersonal.TabIndex = 0;
            this.rbPersonal.Text = "Personal";
            this.rbPersonal.UseVisualStyleBackColor = true;
            this.rbPersonal.CheckedChanged += new System.EventHandler(this.rbTamano_CheckedChanged);
            
            
            this.rbMediana.AutoSize = true;
            this.rbMediana.Location = new System.Drawing.Point(20, 60);
            this.rbMediana.Name = "rbMediana";
            this.rbMediana.Size = new System.Drawing.Size(70, 19);
            this.rbMediana.TabIndex = 1;
            this.rbMediana.Text = "Mediana";
            this.rbMediana.UseVisualStyleBackColor = true;
            this.rbMediana.CheckedChanged += new System.EventHandler(this.rbTamano_CheckedChanged);
            
            this.rbFamiliar.AutoSize = true;
            this.rbFamiliar.Location = new System.Drawing.Point(20, 90);
            this.rbFamiliar.Name = "rbFamiliar";
            this.rbFamiliar.Size = new System.Drawing.Size(67, 19);
            this.rbFamiliar.TabIndex = 2;
            this.rbFamiliar.Text = "Familiar";
            this.rbFamiliar.UseVisualStyleBackColor = true;
            this.rbFamiliar.CheckedChanged += new System.EventHandler(this.rbTamano_CheckedChanged);
            
            this.grpExtras.Controls.Add(this.chkQueso);
            this.grpExtras.Controls.Add(this.chkPepperoni);
            this.grpExtras.Controls.Add(this.chkVegetales);
            this.grpExtras.Enabled = false;
            this.grpExtras.Location = new System.Drawing.Point(225, 215);
            this.grpExtras.Name = "grpExtras";
            this.grpExtras.Size = new System.Drawing.Size(200, 125);
            this.grpExtras.TabIndex = 3;
            this.grpExtras.TabStop = false;
            this.grpExtras.Text = "Extras";
            
            this.chkQueso.AutoSize = true;
            this.chkQueso.Location = new System.Drawing.Point(20, 30);
            this.chkQueso.Name = "chkQueso";
            this.chkQueso.Size = new System.Drawing.Size(86, 19);
            this.chkQueso.TabIndex = 0;
            this.chkQueso.Text = "Queso extra";
            this.chkQueso.UseVisualStyleBackColor = true;
           
            this.chkPepperoni.AutoSize = true;
            this.chkPepperoni.Location = new System.Drawing.Point(20, 60);
            this.chkPepperoni.Name = "chkPepperoni";
            this.chkPepperoni.Size = new System.Drawing.Size(80, 19);
            this.chkPepperoni.TabIndex = 1;
            this.chkPepperoni.Text = "Pepperoni";
            this.chkPepperoni.UseVisualStyleBackColor = true;
            
            this.chkVegetales.AutoSize = true;
            this.chkVegetales.Location = new System.Drawing.Point(20, 90);
            this.chkVegetales.Name = "chkVegetales";
            this.chkVegetales.Size = new System.Drawing.Size(78, 19);
            this.chkVegetales.TabIndex = 2;
            this.chkVegetales.Text = "Vegetales";
            this.chkVegetales.UseVisualStyleBackColor = true;
           
            this.grpEntrega.Controls.Add(this.rbLlevar);
            this.grpEntrega.Controls.Add(this.rbDomicilio);
            this.grpEntrega.Controls.Add(this.rbLocal);
            this.grpEntrega.Location = new System.Drawing.Point(440, 215);
            this.grpEntrega.Name = "grpEntrega";
            this.grpEntrega.Size = new System.Drawing.Size(210, 125);
            this.grpEntrega.TabIndex = 4;
            this.grpEntrega.TabStop = false;
            this.grpEntrega.Text = "Entrega";
           
            this.rbLlevar.AutoSize = true;
            this.rbLlevar.Location = new System.Drawing.Point(20, 30);
            this.rbLlevar.Name = "rbLlevar";
            this.rbLlevar.Size = new System.Drawing.Size(86, 19);
            this.rbLlevar.TabIndex = 0;
            this.rbLlevar.Text = "Para llevar";
            this.rbLlevar.UseVisualStyleBackColor = true;
            
            this.rbDomicilio.AutoSize = true;
            this.rbDomicilio.Location = new System.Drawing.Point(20, 60);
            this.rbDomicilio.Name = "rbDomicilio";
            this.rbDomicilio.Size = new System.Drawing.Size(87, 19);
            this.rbDomicilio.TabIndex = 1;
            this.rbDomicilio.Text = "A domicilio";
            this.rbDomicilio.UseVisualStyleBackColor = true;
            
            this.rbLocal.AutoSize = true;
            this.rbLocal.Location = new System.Drawing.Point(20, 90);
            this.rbLocal.Name = "rbLocal";
            this.rbLocal.Size = new System.Drawing.Size(86, 19);
            this.rbLocal.TabIndex = 2;
            this.rbLocal.Text = "En el local";
            this.rbLocal.UseVisualStyleBackColor = true;
           
            this.pnlResumen.BackColor = System.Drawing.Color.FromArgb(252, 236, 228);
            this.pnlResumen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResumen.Controls.Add(this.lblSubtotalTxt);
            this.pnlResumen.Controls.Add(this.lblSubtotal);
            this.pnlResumen.Controls.Add(this.lblDescuentoTxt);
            this.pnlResumen.Controls.Add(this.lblDescuento);
            this.pnlResumen.Controls.Add(this.lblRecargoTxt);
            this.pnlResumen.Controls.Add(this.lblRecargo);
            this.pnlResumen.Controls.Add(this.lblTotal);
            this.pnlResumen.Location = new System.Drawing.Point(10, 350);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(640, 125);
            this.pnlResumen.TabIndex = 5;
            this.pnlResumen.Visible = false;
            
            this.lblSubtotalTxt.AutoSize = true;
            this.lblSubtotalTxt.Location = new System.Drawing.Point(20, 15);
            this.lblSubtotalTxt.Name = "lblSubtotalTxt";
            this.lblSubtotalTxt.Size = new System.Drawing.Size(56, 15);
            this.lblSubtotalTxt.TabIndex = 0;
            this.lblSubtotalTxt.Text = "Subtotal:";
            
            this.lblSubtotal.AutoSize = true;
            this.lblSubtotal.Location = new System.Drawing.Point(140, 15);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.Size = new System.Drawing.Size(55, 15);
            this.lblSubtotal.TabIndex = 1;
            this.lblSubtotal.Text = "RD$ 0.00";
           
            this.lblDescuentoTxt.AutoSize = true;
            this.lblDescuentoTxt.Location = new System.Drawing.Point(20, 40);
            this.lblDescuentoTxt.Name = "lblDescuentoTxt";
            this.lblDescuentoTxt.Size = new System.Drawing.Size(66, 15);
            this.lblDescuentoTxt.TabIndex = 2;
            this.lblDescuentoTxt.Text = "Descuento:";
            
            this.lblDescuento.AutoSize = true;
            this.lblDescuento.Location = new System.Drawing.Point(140, 40);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.Size = new System.Drawing.Size(55, 15);
            this.lblDescuento.TabIndex = 3;
            this.lblDescuento.Text = "RD$ 0.00";
           
            this.lblRecargoTxt.AutoSize = true;
            this.lblRecargoTxt.Location = new System.Drawing.Point(20, 65);
            this.lblRecargoTxt.Name = "lblRecargoTxt";
            this.lblRecargoTxt.Size = new System.Drawing.Size(56, 15);
            this.lblRecargoTxt.TabIndex = 4;
            this.lblRecargoTxt.Text = "Recargo:";
            
            this.lblRecargo.AutoSize = true;
            this.lblRecargo.Location = new System.Drawing.Point(140, 65);
            this.lblRecargo.Name = "lblRecargo";
            this.lblRecargo.Size = new System.Drawing.Size(55, 15);
            this.lblRecargo.TabIndex = 5;
            this.lblRecargo.Text = "RD$ 0.00";
           
            
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(112, 22, 38);
            this.lblTotal.Location = new System.Drawing.Point(18, 90);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(270, 25);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";
           
            this.pnlBotones.BackColor = System.Drawing.Color.FromArgb(237, 226, 222);
            this.pnlBotones.Controls.Add(this.btnCalcular);
            this.pnlBotones.Controls.Add(this.btnLimpiar);
            this.pnlBotones.Controls.Add(this.btnSalir);
            this.pnlBotones.Location = new System.Drawing.Point(10, 485);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(640, 60);
            this.pnlBotones.TabIndex = 6;
            
            this.btnCalcular.Location = new System.Drawing.Point(80, 13);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(130, 34);
            this.btnCalcular.TabIndex = 0;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            
            this.btnLimpiar.Location = new System.Drawing.Point(255, 13);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(130, 34);
            this.btnLimpiar.TabIndex = 1;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            
            this.btnSalir.Location = new System.Drawing.Point(430, 13);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(130, 34);
            this.btnSalir.TabIndex = 2;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, 555);
            this.Controls.Add(this.pnlEncabezado);
            this.Controls.Add(this.grpCliente);
            this.Controls.Add(this.grpTamano);
            this.Controls.Add(this.grpExtras);
            this.Controls.Add(this.grpEntrega);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.pnlBotones);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "La Toscana - Pedidos";
            this.pnlEncabezado.ResumeLayout(false);
            this.grpCliente.ResumeLayout(false);
            this.grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.grpTamano.ResumeLayout(false);
            this.grpTamano.PerformLayout();
            this.grpExtras.ResumeLayout(false);
            this.grpExtras.PerformLayout();
            this.grpEntrega.ResumeLayout(false);
            this.grpEntrega.PerformLayout();
            this.pnlResumen.ResumeLayout(false);
            this.pnlResumen.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.GroupBox grpTamano;
        private System.Windows.Forms.RadioButton rbPersonal;
        private System.Windows.Forms.RadioButton rbMediana;
        private System.Windows.Forms.RadioButton rbFamiliar;
        private System.Windows.Forms.GroupBox grpExtras;
        private System.Windows.Forms.CheckBox chkQueso;
        private System.Windows.Forms.CheckBox chkPepperoni;
        private System.Windows.Forms.CheckBox chkVegetales;
        private System.Windows.Forms.GroupBox grpEntrega;
        private System.Windows.Forms.RadioButton rbLlevar;
        private System.Windows.Forms.RadioButton rbDomicilio;
        private System.Windows.Forms.RadioButton rbLocal;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblSubtotalTxt;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDescuentoTxt;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblRecargoTxt;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
    }
}

