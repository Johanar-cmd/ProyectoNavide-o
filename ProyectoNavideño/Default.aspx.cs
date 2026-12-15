using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Data;

namespace ProyectoNavideño
{
    public partial class _Default : Page
    {
        // Crear objeto de la clase Conexion
        Conexion conexion = new Conexion();

        // Evento de carga de la pagina
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarJuguetes();
            }
        }

        // Metodo para cargar los juguetes

        private void CargarJuguetes()
        {
            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    // Abrir la conexion
                    conn.Open();

                    // Consulta SQL
                    string consulta = "SELECT * FROM Juguetes ORDER BY IdJuguete";

                    // Crear el adaptador de datos
                    using (SqlDataAdapter adaptador =
                        new SqlDataAdapter(consulta, conn))
                    {
                        // Crear una tabla temporal en memoria
                        DataTable tabla = new DataTable();

                        // Llenar la tabla con los registros
                        adaptador.Fill(tabla);

                        // Asignar los registros al Repeater
                        rptJuguetes.DataSource = tabla;

                        // Mostrar los registros
                        rptJuguetes.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                lblEstado.Text = "Error al cargar los juguetes.";

                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        // BOTON AGREGAR AL CARRITO

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            // Identificar el boton seleccionado
            Button boton = (Button)sender;

            // Obtener el identificador del juguete
            int idJuguete = Convert.ToInt32(boton.CommandArgument);

            // Crear la lista del carrito
            List<ProductoCarrito> listaCarrito;

            // Verificar si existe un carrito en la sesion
            if (Session["Carrito"] == null)
            {
                listaCarrito = new List<ProductoCarrito>();
            }
            else
            {
                listaCarrito = (List<ProductoCarrito>)Session["Carrito"];
            }

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();

                    // Consultar el juguete seleccionado

                    string consulta = "SELECT * FROM Juguetes " +
                                      "WHERE IdJuguete = @IdJuguete";

                    using (SqlCommand comando = new SqlCommand(consulta, conn))
                    {
                        comando.Parameters.AddWithValue(
                            "@IdJuguete", idJuguete);

                        using (SqlDataReader lector = comando.ExecuteReader())
                        {
                            if (lector.Read())
                            {
                                int existencias = Convert.ToInt32(
                                    lector["Existencias"]);

                                // Verificar existencias

                                if (existencias <= 0)
                                {
                                    lblEstado.Text = "Producto agotado.";
                                    lblEstado.ForeColor = System.Drawing.Color.Red;
                                    return;
                                }

                                // Buscar si el producto ya existe en el carrito

                                ProductoCarrito encontrado = null;

                                foreach (ProductoCarrito producto in listaCarrito)
                                {
                                    if (producto.IdJuguete == idJuguete)
                                    {
                                        encontrado = producto;
                                        break;
                                    }
                                }

                                // Si el producto ya existe

                                if (encontrado != null)
                                {
                                    if (encontrado.Cantidad < existencias)
                                    {
                                        encontrado.Cantidad++;
                                    }
                                    else
                                    {
                                        lblEstado.Text = "No hay más unidades disponibles.";
                                        lblEstado.ForeColor = System.Drawing.Color.Red;
                                        return;
                                    }
                                }
                                else
                                {
                                    // Crear un nuevo producto

                                    ProductoCarrito nuevo = new ProductoCarrito();

                                    nuevo.IdJuguete = idJuguete;

                                    nuevo.Nombre = lector["Nombre"].ToString();

                                    nuevo.Precio = Convert.ToDecimal(
                                        lector["Precio"]);

                                    nuevo.Cantidad = 1;

                                    nuevo.Imagen = lector["Imagen"].ToString();

                                    // Agregar el producto a la lista

                                    listaCarrito.Add(nuevo);
                                }

                                // Guardar el carrito en la sesion

                                Session["Carrito"] = listaCarrito;

                                // Mostrar mensaje

                                lblEstado.Text = "Producto agregado al carrito exitosamente.";

                                lblEstado.ForeColor = System.Drawing.Color.Green;
                            }
                            else
                            {
                                lblEstado.Text = "El producto ya no existe.";
                                lblEstado.ForeColor = System.Drawing.Color.Red;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                lblEstado.Text = "Error al consultar el producto.";

                lblEstado.ForeColor = System.Drawing.Color.Red;

                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }



    }
}