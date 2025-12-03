using System;
using System.Data;
using TechSales.CapaDatos;

namespace TechSales.CapaNegocio
{
    public class CN_Producto
    {
        private CD_Producto objDatos = new CD_Producto();

        public DataTable ListarProductos()
        {
            return objDatos.Listar();
        }

        public void InsertarProducto(string codigo, string nombre, string precioTexto, string stockTexto)
        {
            // Validaciones simples antes de enviar a BD
            decimal precio = Convert.ToDecimal(precioTexto);
            int stock = Convert.ToInt32(stockTexto);

            objDatos.Insertar(codigo, nombre, precio, stock);
        }
    }
}