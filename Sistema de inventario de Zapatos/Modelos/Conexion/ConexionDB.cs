using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Modelos.Conexion
{
    public class ConexionDB
    {
        private static string servidor = "DESKTOP-JVGVM0A\\SQLEXPRESS";
        private static string basedatos = "ZapatosDB20250353";

        public static SqlConnection conectar()
        {
            try
            {
                string cadena = $"Data Source={servidor};Initial Catalog={basedatos};Integrated Security=true";
                SqlConnection conexion = new SqlConnection(cadena);
                conexion.Open();
                return conexion;
            }
            catch (Exception ex)
            {
                return null ;
            }
        }
    }
}
