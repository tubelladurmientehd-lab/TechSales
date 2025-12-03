using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms; // Para MessageBox

namespace TechSales.CapaDatos
{
    public class CD_Producto
    {
        private Conexion conexion = new Conexion();

        // MÉTODO LISTAR (READ)
        public DataTable Listar()
        {
            DataTable tabla = new DataTable();
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                try
                {
                    // Consulta simple
                    string query = "SELECT IdProducto, Codigo, Nombre, Precio, Stock FROM Productos";
                    SqlCommand cmd = new SqlCommand(query, con);
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    tabla.Load(reader);
                }
                catch (Exception ex)
                {
                    // En lugar de MessageBox, pasamos el error hacia arriba
                    throw ex;
                }
            }
            return tabla;
        }

        // MÉTODO INSERTAR (CREATE)
        public void Insertar(string codigo, string nombre, decimal precio, int stock)
        {
            using (SqlConnection con = conexion.ObtenerConexion())
            {
                try
                {
                    string query = "INSERT INTO Productos (Codigo, Nombre, Precio, Stock) VALUES (@c, @n, @p, @s)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@c", codigo);
                    cmd.Parameters.AddWithValue("@n", nombre);
                    cmd.Parameters.AddWithValue("@p", precio);
                    cmd.Parameters.AddWithValue("@s", stock);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al insertar: " + ex.Message);
                }
            }
        }
    }
}