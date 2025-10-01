using System.Security.Cryptography.X509Certificates;

namespace Tienda_en_linea
{
    public partial class Form1 : Form
    {
        List<TiendaenLinea> productos = new List<TiendaenLinea>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            TiendaenLinea nuevo = new TiendaenLinea(txtNombre.Text, Convert.ToInt32(txtPrecio.Text), Convert.ToInt32(txtcantidadDisponible.Text));
            productos.Add(nuevo);
            
        }

        private void btnMostrar_Click(object sender, EventArgs e)
        {
            string nombreBuscado = txtNombre.Text;
            TiendaenLinea productoEncontrado = null;


            foreach (TiendaenLinea p in productos)
            {
                if (p.getProductos() == nombreBuscado)
                {
                    productoEncontrado = p;
                    break;
                }
            }


            if (productoEncontrado != null)
            {

                txtNombre.Text = productoEncontrado.getProductos();
                txtPrecio.Text = productoEncontrado.getPrecio().ToString();
                txtcantidadDisponible.Text = productoEncontrado.getcantidadDisponible().ToString();
            }
            else
            {
                MessageBox.Show("Producto no encontrado");
                txtNombre.Text = " ";
            }
        }


        private void btnModificar_Click(object sender, EventArgs e)
        {
            string nombreBuscado = txtNombre.Text;
            TiendaenLinea productoEncontrado = null;

            foreach (TiendaenLinea p in productos)
            {
                if (p.getProductos() == nombreBuscado)
                {
                    productoEncontrado = p;
                    break;
                }
            }

            if (productoEncontrado != null)
            {

                productoEncontrado.setPrecio(Convert.ToInt32(txtPrecio.Text));
                productoEncontrado.setProductosDisponible(Convert.ToInt32(txtcantidadDisponible.Text));

                MessageBox.Show("Producto modificado correctamente");
                txtNombre.Text = "";
                txtPrecio.Text = "";
                txtcantidadDisponible.Text = "";
                txtVender.Text = "";
            }
            else
            {
                MessageBox.Show("Producto no encontrado");
            }
        }

        private void btnVender_Click(object sender, EventArgs e)
        {


            string nombreBuscado = txtNombre.Text;
            int cantidadAVender = Convert.ToInt32(txtVender.Text);

            TiendaenLinea productoEncontrado = null;


            foreach (TiendaenLinea p in productos)
            {
                if (p.getProductos() == nombreBuscado)
                {
                    productoEncontrado = p;
                    break;
                }
            }

            if (productoEncontrado != null)
            {

                if (productoEncontrado.getcantidadDisponible() >= cantidadAVender)
                {
                    productoEncontrado.setVenderProducto(cantidadAVender);

                    txtPrecio.Text = productoEncontrado.getPrecio().ToString();
                    txtcantidadDisponible.Text = productoEncontrado.getcantidadDisponible().ToString();

                    MessageBox.Show("Venta realizada correctamente");
                    txtNombre.Text = "";
                    txtPrecio.Text = "";
                    txtcantidadDisponible.Text = "";
                    txtVender.Text = "";

                }
                else
                {
                    MessageBox.Show("No hay suficiente producto para realizar la venta");
                }
            }
            else
            {
                MessageBox.Show("Producto no encontrado");
            }
        }

        private void txtPrecio_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

