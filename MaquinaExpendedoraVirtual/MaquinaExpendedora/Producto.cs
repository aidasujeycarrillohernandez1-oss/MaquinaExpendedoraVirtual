using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaquinaExpendedoraVirtual.MaquinaExpendedora
{
    namespace MaquinaExpendedoraVirtual
    {
        public class Producto
        {
            private string nombre;
            private double precio;
            private int inventario;

            public Producto(string nombre, double precio, int inventario)
            {
                this.nombre = nombre;
                this.precio = precio;
                this.inventario = inventario;
            }

            public string ObtenerNombre()
            {
                return nombre;
            }

            public double ObtenerPrecio()
            {
                return precio;
            }

            public int ObtenerInventario()
            {
                return inventario;
            }

            public double Comprar(int cantidad)
            {
                if (cantidad <= 0)
                    return -1;

                if (inventario >= cantidad)
                {
                    inventario -= cantidad;
                    return precio * cantidad;
                }

                return -1;
            }
        }
    }
}
    