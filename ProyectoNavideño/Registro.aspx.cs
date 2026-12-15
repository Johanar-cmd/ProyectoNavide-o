using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Drawing;
using System.Net.Mail;

namespace ProyectoNavideño
{
    public partial class Registro : Page
    {
        // Crear objeto de la clase Conexion
        Conexion conexion = new Conexion();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        // BOTON REGISTRAR

        protected void btnRegistrar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios

            if (txtCedula.Text.Trim() == "" ||
                txtNombre.Text.Trim() == "" ||
                txtApellido1.Text.Trim() == "" ||
                txtTelefono.Text.Trim() == "" ||
                txtCorreo.Text.Trim() == "")
            {
                lblMensaje.Text = "Complete todos los campos obligatorios.";
                lblMensaje.ForeColor = Color.Red;
                return;
            }

            // Validar correo electronico

            try
            {
                MailAddress correo = new MailAddress(txtCorreo.Text.Trim());

                if (correo.Address != txtCorreo.Text.Trim())
                {
                    lblMensaje.Text = "Ingrese un correo electrónico válido.";
                    lblMensaje.ForeColor = Color.Red;
                    return;
                }
            }
            catch (FormatException)
            {
                lblMensaje.Text = "Ingrese un correo electrónico válido.";
                lblMensaje.ForeColor = Color.Red;
                return;
            }

            try
            {
                using (SqlConnection conn = conexion.ObtenerConexion())
                {
                    conn.Open();

                    // Verificar si la cedula ya existe

                    string consulta = "SELECT COUNT(*) FROM Clientes " +
                                      "WHERE Cedula = @Cedula";

                    using (SqlCommand verificar = new SqlCommand(consulta, conn))
                    {
                        verificar.Parameters.AddWithValue(
                            "@Cedula", txtCedula.Text.Trim());

                        int cantidad = Convert.ToInt32(
                            verificar.ExecuteScalar());

                        if (cantidad > 0)
                        {
                            lblMensaje.Text = "Esta cédula ya se encuentra registrada.";
                            lblMensaje.ForeColor = Color.Red;
                            return;
                        }
                    }

                    // Registrar el cliente

                    string insertar = @"INSERT INTO Clientes
                        (Cedula, Nombre, Apellido1, Apellido2, Telefono, Correo)
                        VALUES
                        (@Cedula, @Nombre, @Apellido1, @Apellido2, @Telefono, @Correo)";

                    using (SqlCommand comando = new SqlCommand(insertar, conn))
                    {
                        comando.Parameters.AddWithValue(
                            "@Cedula", txtCedula.Text.Trim());

                        comando.Parameters.AddWithValue(
                            "@Nombre", txtNombre.Text.Trim());

                        comando.Parameters.AddWithValue(
                            "@Apellido1", txtApellido1.Text.Trim());

                        comando.Parameters.AddWithValue(
                            "@Apellido2", txtApellido2.Text.Trim());

                        comando.Parameters.AddWithValue(
                            "@Telefono", txtTelefono.Text.Trim());

                        comando.Parameters.AddWithValue(
                            "@Correo", txtCorreo.Text.Trim());

                        // Ejecutar el registro

                        comando.ExecuteNonQuery();

                        lblMensaje.Text = "Cliente registrado exitosamente.";
                        lblMensaje.ForeColor = Color.Green;

                        LimpiarCampos();
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    lblMensaje.Text = "Esta cédula ya se encuentra registrada.";
                }
                else
                {
                    lblMensaje.Text = "Error al registrar el cliente.";
                }

                lblMensaje.ForeColor = Color.Red;

                System.Diagnostics.Debug.WriteLine(ex.Message);
            }
        }

        // BOTON LIMPIAR

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();

            lblMensaje.Text = "";
        }

        // METODO PARA LIMPIAR LOS CAMPOS

        private void LimpiarCampos()
        {
            txtCedula.Text = "";
            txtNombre.Text = "";
            txtApellido1.Text = "";
            txtApellido2.Text = "";
            txtTelefono.Text = "";
            txtCorreo.Text = "";

            txtCedula.Focus();
        }
    }
}