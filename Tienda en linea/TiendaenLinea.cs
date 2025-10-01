using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tienda_en_linea
{
    class TiendaenLinea
    {
        private string nombre;
        private int precio;
        private int cantidadDisponible;

        public TiendaenLinea(string nombre, int precio, int cantidadDisponible)
        {
            this.nombre = nombre;
            this.precio = precio;
            this.cantidadDisponible = cantidadDisponible;
        }

        public string getProductos()
        {
            return nombre;
        }
        public void setPrecio(int nuevoPrecio)
        {
            precio = nuevoPrecio;
        }
        public void setProductosDisponible(int cantidad)
        {
            cantidadDisponible = cantidad;
        }
        public void setVenderProducto(int cantidad)
        {
            cantidadDisponible -= cantidad;
        }
        public int getPrecio()
        {
            return precio;
        }
      
        public int getcantidadDisponible()
        {
            return cantidadDisponible;
        }
    }
}
