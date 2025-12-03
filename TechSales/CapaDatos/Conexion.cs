using System.Data.SqlClient;

namespace TechSales.CapaDatos
{
    public class Conexion
    {
        // Ajusta "Server=." si tu SQL local se llama diferente.
        // Si usas autenticación de Windows, "Integrated Security=True" funciona.
        // Prueba cambiando el punto (.) por .\SQLEXPRESS
        public static string cadena = "Server=.\\SQLEXPRESS01;Database=TechSalesDB;Integrated Security=True";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}