using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ProyectoNavideño
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // ACTUALIZAR CONTADOR DEL CARRITO

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            List<ProductoCarrito> listaCarrito =
                (List<ProductoCarrito>)Session["Carrito"];

            int cantidad = 0;

            if (listaCarrito != null)
            {
                foreach (ProductoCarrito producto in listaCarrito)
                {
                    cantidad = cantidad + producto.Cantidad;
                }
            }

            lblCantidadCarrito.Text = cantidad.ToString();
        }

    }
}