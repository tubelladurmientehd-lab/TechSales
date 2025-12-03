using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System;
using System.IO; // Para manejo de archivos
using System.Threading.Tasks; // Para Async
using System.Windows.Forms;
using TechSales.CapaNegocio;

namespace TechSales
{
    public partial class Form1 : Form
    {
        CN_Producto objNegocio = new CN_Producto();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                CargarGrid();
            }
            catch (Exception ex)
            {
                // AQUÍ es donde sí se puede usar MessageBox
                MessageBox.Show("Ocurrió un error: " + ex.Message);
            }
        }

        private void CargarGrid()
        {
            dataGridView1.DataSource = objNegocio.ListarProductos();
        }



        private async Task GenerarReporteAsync()
        {
            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "ReporteInventario.txt");

            using (StreamWriter writer = new StreamWriter(ruta))
            {
                await writer.WriteLineAsync("--- REPORTE DE INVENTARIO ---");
                await writer.WriteLineAsync($"Fecha: {DateTime.Now}");
                await writer.WriteLineAsync("-----------------------------");

                // Recorremos el Grid para escribir en el archivo
                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.Cells[0].Value != null)
                    {
                        string linea = $"{row.Cells["Nombre"].Value} - Stock: {row.Cells["Stock"].Value}";
                        await writer.WriteLineAsync(linea);
                    }
                }
            }
            // Simulamos una demora para que se note el Async
            await Task.Delay(2000);
        }

        private void LimpiarCampos()
        {
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtPrecio.Text = "";
            txtStock.Text = "";
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            try
            {
                objNegocio.InsertarProducto(txtCodigo.Text, txtNombre.Text, txtPrecio.Text, txtStock.Text);
                MessageBox.Show("Producto guardado correctamente");
                CargarGrid(); // Recargar la tabla
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Revise los datos numéricos.");
            }

        }

        private async void btnExportar_Click_1(object sender, EventArgs e)
        {
            // Código para el reporte
            btnExportar.Text = "Generando...";
            btnExportar.Enabled = false;

            await GenerarReporteAsync();

            btnExportar.Text = "Exportar Reporte";
            btnExportar.Enabled = true;
            MessageBox.Show("Reporte generado.");
        }
    }
}
