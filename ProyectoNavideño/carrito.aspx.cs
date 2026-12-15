using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Drawing;

namespace ProyectoNavideño
{
    public partial class Carrito : System.Web.UI.Page
    {
        // Crear objeto de conexion

        Conexion conexion = new Conexion();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCarrito();
            }
        }

        // METODO PARA CARGAR EL CARRITO

        private void CargarCarrito()
        {
            // Recuperar la lista de la sesion

            List<ProductoCarrito> listaCarrito =
                (List<ProductoCarrito>)Session["Carrito"];

            // Verificar si existen productos

            if (listaCarrito != null && listaCarrito.Count > 0)
            {
                // Mostrar los productos en el GridView

                gvCarrito.DataSource = listaCarrito;
                gvCarrito.DataBind();

                // Calcular el total

                decimal total = 0;

                foreach (ProductoCarrito producto in listaCarrito)
                {
                    total = total + producto.Subtotal;
                }

                // Mostrar el total

                lblTotal.Text = "Total: ₡ " + total.ToString("N2");

                lblMensaje.Text = "";

                btnVaciar.Enabled = true;
            }
            else
            {
                // Carrito vacio

                gvCarrito.DataSource = null;
                gvCarrito.DataBind();

                lblMensaje.Text = "Tu carrito está vacío.";

                lblTotal.Text = "Total: ₡ 0.00";

                btnVaciar.Enabled = false;
            }
        }

        // ELIMINAR UN PRODUCTO

        protected void gvCarrito_RowDeleting(
            object sender, GridViewDeleteEventArgs e)
        {
            List<ProductoCarrito> listaCarrito =
                (List<ProductoCarrito>)Session["Carrito"];

            if (listaCarrito != null)
            {
                int idJuguete = Convert.ToInt32(
                    gvCarrito.DataKeys[e.RowIndex].Value);

                for (int i = 0; i < listaCarrito.Count; i++)
                {
                    if (listaCarrito[i].IdJuguete == idJuguete)
                    {
                        listaCarrito.RemoveAt(i);
                        break;
                    }
                }

                Session["Carrito"] = listaCarrito;
            }

            CargarCarrito();
        }

        // VACIAR TODO EL CARRITO

        protected void btnVaciar_Click(object sender, EventArgs e)
        {
            Session.Remove("Carrito");

            CargarCarrito();
        }

        // BOTON BUSCAR CLIENTE

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            // Eliminar cualquier identificacion anterior

            Session.Remove("IdCliente");
            Session.Remove("CedulaCliente");

            // Validar campo vacio

            if (txtCedula.Text.Trim() == "")
            {
                lblCliente.Text = "Ingrese una cédula.";
                lblCliente.ForeColor = Color.Red;
                return;
            }

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    // Abrir conexion

                    conn.Open();

                    // Consulta SQL

                    string consulta = @"SELECT IdCliente, Nombre,
                                Apellido1, Apellido2
                                FROM Clientes
                                WHERE Cedula = @Cedula";

                    using (SqlCommand comando = new SqlCommand(consulta, conn))
                    {
                        // Asignar el parametro

                        comando.Parameters.AddWithValue(
                            "@Cedula", txtCedula.Text.Trim());

                        // Ejecutar la consulta

                        using (SqlDataReader lector = comando.ExecuteReader())
                        {
                            // Verificar si existe el cliente

                            if (lector.Read())
                            {
                                // Guardar el identificador del cliente

                                Session["IdCliente"] =
                                    Convert.ToInt32(lector["IdCliente"]);

                                Session["CedulaCliente"] =
                                    txtCedula.Text.Trim();

                                // Obtener el nombre completo

                                string nombreCompleto =
                                    lector["Nombre"].ToString() + " " +
                                    lector["Apellido1"].ToString() + " " +
                                    lector["Apellido2"].ToString();

                                // Mostrar el resultado

                                lblCliente.Text = "Cliente encontrado: " +
                                    Server.HtmlEncode(nombreCompleto);

                                lblCliente.ForeColor = Color.Green;
                            }
                            else
                            {
                                lblCliente.Text =
                                    "Cliente no registrado. Debe registrarse primero.";

                                lblCliente.ForeColor = Color.Red;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                lblCliente.Text = "Error al consultar el cliente.";

                lblCliente.ForeColor = Color.Red;

                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        // BOTON CONFIRMAR COMPRA

        protected void btnConfirmar_Click(object sender, EventArgs e)
        {
            // Recuperar el carrito de la sesion

            List<ProductoCarrito> listaCarrito =
                (List<ProductoCarrito>)Session["Carrito"];

            // Validar que existan productos

            if (listaCarrito == null || listaCarrito.Count == 0)
            {
                lblVenta.Text = "El carrito está vacío.";
                lblVenta.ForeColor = Color.Red;
                return;
            }

            // Validar que exista un cliente identificado

            if (Session["IdCliente"] == null ||
                Session["CedulaCliente"] == null ||
                Session["CedulaCliente"].ToString() != txtCedula.Text.Trim())
            {
                lblVenta.Text = "Primero debe buscar al cliente.";
                lblVenta.ForeColor = Color.Red;
                return;
            }

            // Obtener el identificador del cliente

            int idCliente = Convert.ToInt32(Session["IdCliente"]);

            // Calcular el total de la compra

            decimal total = 0;

            foreach (ProductoCarrito producto in listaCarrito)
            {
                if (producto.Cantidad <= 0)
                {
                    lblVenta.Text = "Cantidad de producto incorrecta.";
                    lblVenta.ForeColor = Color.Red;
                    return;
                }

                total = total + producto.Subtotal;
            }

            int idVenta;

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    // Abrir conexion

                    conn.Open();

                    // Iniciar transaccion

                    using (SqlTransaction transaccion = conn.BeginTransaction())
                    {
                        // REGISTRAR LA VENTA

                        string insertarVenta = @"INSERT INTO Ventas
                    (IdCliente, Total)
                    OUTPUT INSERTED.IdVenta
                    VALUES (@IdCliente, @Total)";

                        using (SqlCommand comandoVenta =
                            new SqlCommand(insertarVenta, conn, transaccion))
                        {
                            comandoVenta.Parameters.AddWithValue(
                                "@IdCliente", idCliente);

                            comandoVenta.Parameters.AddWithValue(
                                "@Total", total);

                            // Obtener el numero de venta generado

                            idVenta = Convert.ToInt32(
                                comandoVenta.ExecuteScalar());
                        }

                        // RECORRER LOS PRODUCTOS DEL CARRITO

                        foreach (ProductoCarrito producto in listaCarrito)
                        {
                            // ACTUALIZAR INVENTARIO

                            string actualizarInventario = @"
                        UPDATE Juguetes
                        SET Existencias = Existencias - @Cantidad
                        WHERE IdJuguete = @IdJuguete
                        AND Existencias >= @Cantidad
                        AND Precio = @Precio";

                            using (SqlCommand comandoInventario =
                                new SqlCommand(actualizarInventario,
                                    conn, transaccion))
                            {
                                comandoInventario.Parameters.AddWithValue(
                                    "@Cantidad", producto.Cantidad);

                                comandoInventario.Parameters.AddWithValue(
                                    "@IdJuguete", producto.IdJuguete);

                                comandoInventario.Parameters.AddWithValue(
                                    "@Precio", producto.Precio);

                                int filasAfectadas =
                                    comandoInventario.ExecuteNonQuery();

                                // Verificar existencias y precio

                                if (filasAfectadas == 0)
                                {
                                    transaccion.Rollback();

                                    lblVenta.Text =
                                        "Existencias insuficientes o precio modificado para: "
                                        + Server.HtmlEncode(producto.Nombre)
                                        + ". Revise el carrito.";

                                    lblVenta.ForeColor = Color.Red;

                                    return;
                                }
                            }

                            // REGISTRAR DETALLE DE VENTA

                            string insertarDetalle = @"
                        INSERT INTO DetalleVenta
                        (IdVenta, IdJuguete, Cantidad, PrecioUnitario)
                        VALUES
                        (@IdVenta, @IdJuguete, @Cantidad, @PrecioUnitario)";

                            using (SqlCommand comandoDetalle =
                                new SqlCommand(insertarDetalle,
                                    conn, transaccion))
                            {
                                comandoDetalle.Parameters.AddWithValue(
                                    "@IdVenta", idVenta);

                                comandoDetalle.Parameters.AddWithValue(
                                    "@IdJuguete", producto.IdJuguete);

                                comandoDetalle.Parameters.AddWithValue(
                                    "@Cantidad", producto.Cantidad);

                                comandoDetalle.Parameters.AddWithValue(
                                    "@PrecioUnitario", producto.Precio);

                                comandoDetalle.ExecuteNonQuery();
                            }
                        }

                        // CONFIRMAR TODOS LOS CAMBIOS

                        transaccion.Commit();
                    }
                }
            }
            catch (SqlException ex)
            {
                lblVenta.Text =
                    "Error al procesar la venta. Verifique SQL Server antes de reintentar.";

                lblVenta.ForeColor = Color.Red;

                System.Diagnostics.Debug.WriteLine(ex.Message);

                return;
            }

            // LIMPIAR LA SESION DESPUES DE CONFIRMAR

            Session.Remove("Carrito");
            Session.Remove("IdCliente");
            Session.Remove("CedulaCliente");

            // Limpiar campos

            txtCedula.Text = "";
            lblCliente.Text = "";

            // Actualizar el carrito

            CargarCarrito();

            // Mostrar resultado de la compra

            lblVenta.Text = "Compra realizada exitosamente. Venta N.º "
                + idVenta + " - Total: ₡ " + total.ToString("N2");

            lblVenta.ForeColor = Color.Green;
        }
    }
}