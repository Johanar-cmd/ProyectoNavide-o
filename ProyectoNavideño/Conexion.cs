using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;

namespace ProyectoNavideño
{
    public class Conexion
    {
        // Obtener la cadena de conexion desde Web.config
        private readonly string cadenaConexion =
            ConfigurationManager.ConnectionStrings["ConexionTienda"].ConnectionString;

        // Metodo para obtener la conexion a SQL Server
        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }


    }
}