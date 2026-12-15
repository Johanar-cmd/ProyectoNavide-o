using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProyectoNavideño
{
    public class ProductoCarrito
    {
        // Propiedades del producto

        public int IdJuguete { get; set; }

        public string Nombre { get; set; }

        public decimal Precio { get; set; }

        public int Cantidad { get; set; }

        public string Imagen { get; set; }

        // Calcular el subtotal

        public decimal Subtotal
        {
            get
            {
                return Precio * Cantidad;
            }
        }
    }
}