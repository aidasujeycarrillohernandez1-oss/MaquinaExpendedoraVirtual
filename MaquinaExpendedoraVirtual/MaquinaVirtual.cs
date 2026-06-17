using MaquinaExpendedoraVirtual.MaquinaExpendedora;
using MaquinaExpendedoraVirtual.MaquinaExpendedora.MaquinaExpendedoraVirtual;
using System;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms;

namespace MaquinaExpendedoraVirtual
{
    public partial class MaquinaVirtual : Form
    {
        List<Producto> productos = new List<Producto>();

        public MaquinaVirtual()
        {
            InitializeComponent();

            productos.Add(new Producto("Papas", 15, 10));
            productos.Add(new Producto("Chocolate", 20, 8));
            productos.Add(new Producto("Coca Cola", 25, 15));
            productos.Add(new Producto("Jugo", 18, 12));

            MostrarProductos();
            ActualizarVitrina();
        }

        private void MostrarProductos()
        {
            cmbProductos.Items.Clear();

            foreach (Producto p in productos)
            {
                cmbProductos.Items.Add(p.ObtenerNombre());
            }

            cmbProductos.SelectedIndex = 0;
        }

        private void ActualizarVitrina()
        {
            lblPapas.Text =
                $"Papas - Precio: ${productos[0].ObtenerPrecio()} - Stock: {productos[0].ObtenerInventario()}";

            lblChocolate.Text =
                $"Chocolate - Precio: ${productos[1].ObtenerPrecio()} - Stock: {productos[1].ObtenerInventario()}";

            lblCocaCola.Text =
                $"Coca Cola - Precio: ${productos[2].ObtenerPrecio()} - Stock: {productos[2].ObtenerInventario()}";

            lblJugo.Text =
                $"Jugo - Precio: ${productos[3].ObtenerPrecio()} - Stock: {productos[3].ObtenerInventario()}";
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            Producto productoSeleccionado =
                productos[cmbProductos.SelectedIndex];

            int cantidad = (int)nudCantidad.Value;

            double total = productoSeleccionado.Comprar(cantidad);

            if (total > 0)
            {
                MessageBox.Show(
                    $"Compra realizada correctamente\n\n" +
                    $"Producto: {productoSeleccionado.ObtenerNombre()}\n" +
                    $"Cantidad: {cantidad}\n" +
                    $"Total a pagar: ${total}",
                    "Compra Exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                ActualizarVitrina();
            }
            else
            {
                MessageBox.Show(
                    "No hay suficiente stock disponible.",
                    "Sin Stock",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        
    }
}


