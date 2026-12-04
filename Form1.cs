using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Pedro_Pizzeria_La_toscana
{
    public partial class Form1 : Form
    {
        
        private const decimal PRECIO_PERSONAL = 250m;
        private const decimal PRECIO_MEDIANA = 450m;
        private const decimal PRECIO_FAMILIAR = 700m;

        
        private const decimal PRECIO_QUESO = 80m;
        private const decimal PRECIO_PEPPERONI = 100m;
        private const decimal PRECIO_VEGETALES = 60m;

        
        private const decimal DESCUENTO_LLEVAR = 0.05m;     
        private const decimal RECARGO_DOMICILIO = 150m;     

        
        private static readonly Color ROJO_OSCURO = Color.FromArgb(112, 22, 38);
        private static readonly Color ROJO_CLARO = Color.FromArgb(176, 58, 46);
        private static readonly Color ROJO_BORDE = Color.FromArgb(214, 96, 88);

       
        private static readonly CultureInfo Cultura = CultureInfo.InvariantCulture;

        public Form1()
        {
            InitializeComponent();
            AplicarEstilo();
        }

       
        private void AplicarEstilo()
        {
            
            lblTitulo.BackColor = Color.Transparent;
            lblSubtitulo.BackColor = Color.Transparent;
            pnlEncabezado.Paint += pnlEncabezado_Paint;

           
            pnlResumen.BorderStyle = BorderStyle.None;
            pnlResumen.Paint += pnlResumen_Paint;

            
            Font fuenteTitulo = new Font(Font, FontStyle.Bold);
            GroupBox[] grupos = { grpCliente, grpTamano, grpExtras, grpEntrega };
            foreach (GroupBox grupo in grupos)
            {
                grupo.ForeColor = ROJO_OSCURO;
                grupo.Font = fuenteTitulo;
                foreach (Control control in grupo.Controls)
                {
                    control.ForeColor = SystemColors.ControlText;
                    control.Font = Font;
                }
            }
        }

       
        private void pnlEncabezado_Paint(object sender, PaintEventArgs e)
        {
            using (LinearGradientBrush pincel = new LinearGradientBrush(
                pnlEncabezado.ClientRectangle, ROJO_OSCURO, ROJO_CLARO, LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(pincel, pnlEncabezado.ClientRectangle);
            }
        }

        
        private void pnlResumen_Paint(object sender, PaintEventArgs e)
        {
            using (Pen lapiz = new Pen(ROJO_BORDE, 1))
            {
                e.Graphics.DrawRectangle(lapiz, 0, 0, pnlResumen.Width - 1, pnlResumen.Height - 1);
            }
        }

       
        private void rbTamano_CheckedChanged(object sender, EventArgs e)
        {
            grpExtras.Enabled = rbPersonal.Checked || rbMediana.Checked || rbFamiliar.Checked;
        }

        
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            
            if (txtNombre.Text.Trim() == "")
            {
                MostrarError("Escribe el nombre completo del cliente.");
                txtNombre.Focus();
                return;
            }

           
            if (txtTelefono.Text.Trim() == "")
            {
                MostrarError("Escribe el teléfono del cliente.");
                txtTelefono.Focus();
                return;
            }

           
            if (!rbPersonal.Checked && !rbMediana.Checked && !rbFamiliar.Checked)
            {
                MostrarError("Selecciona el tamaño de la pizza.");
                return;
            }

           
            if (!rbLlevar.Checked && !rbDomicilio.Checked && !rbLocal.Checked)
            {
                MostrarError("Selecciona el tipo de entrega.");
                return;
            }

           
            decimal precioTamano = 0m;
            if (rbPersonal.Checked)
            {
                precioTamano = PRECIO_PERSONAL;
            }
            else if (rbMediana.Checked)
            {
                precioTamano = PRECIO_MEDIANA;
            }
            else if (rbFamiliar.Checked)
            {
                precioTamano = PRECIO_FAMILIAR;
            }

           
            decimal extras = 0m;
            if (chkQueso.Checked)
            {
                extras += PRECIO_QUESO;
            }
            if (chkPepperoni.Checked)
            {
                extras += PRECIO_PEPPERONI;
            }
            if (chkVegetales.Checked)
            {
                extras += PRECIO_VEGETALES;
            }

            
            int cantidad = (int)nudCantidad.Value;
            decimal subtotal = (precioTamano + extras) * cantidad;

            
            decimal descuento = 0m;
            decimal recargo = 0m;
            if (rbLlevar.Checked)
            {
                descuento = subtotal * DESCUENTO_LLEVAR;
            }
            else if (rbDomicilio.Checked)
            {
                recargo = RECARGO_DOMICILIO;
            }

           
            decimal total = subtotal - descuento + recargo;

            
            lblSubtotal.Text = Moneda(subtotal);
            lblDescuento.Text = Moneda(descuento);
            lblRecargo.Text = Moneda(recargo);
            lblTotal.Text = "TOTAL A PAGAR: " + Moneda(total);
            pnlResumen.Visible = true;
        }

        
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
           
            txtNombre.Clear();
            txtTelefono.Clear();
            nudCantidad.Value = nudCantidad.Minimum;

            
            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;
            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            
            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;
            grpExtras.Enabled = false;

           
            pnlResumen.Visible = false;
            lblSubtotal.Text = Moneda(0m);
            lblDescuento.Text = Moneda(0m);
            lblRecargo.Text = Moneda(0m);
            lblTotal.Text = "TOTAL A PAGAR: " + Moneda(0m);

            txtNombre.Focus();
        }

        
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea salir de la aplicación?", "Confirmar salida",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }

        

        
        private void MostrarError(string mensaje)
        {
            pnlResumen.Visible = false;
            MessageBox.Show(mensaje, "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        
        private string Moneda(decimal valor)
        {
            return "RD$ " + valor.ToString("N2", Cultura);
        }
    }
}
