using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Archivo_de_texto
{
    public partial class Form1 : Form
    {
        List<Producto> productos = new List<Producto>();
        string rutaArchivo = "productos.txt";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarArchivo();
            MostrarDatos();
            dgvProductos.AllowUserToAddRows = false;

            CargarArchivo();
            MostrarDatos();
        }

        private void CargarArchivo()
        {
            productos.Clear();

            if (File.Exists(rutaArchivo))
            {
                string[] lineas = File.ReadAllLines(rutaArchivo);

                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split('|');

                    if (datos.Length == 4)
                    {
                        productos.Add(new Producto
                        {
                            Codigo = datos[0],
                            Nombre = datos[1],
                            Precio = decimal.Parse(datos[2]),
                            Stock = int.Parse(datos[3])
                        });
                    }
                }
            }
        }

        private void MostrarDatos()
        {
            dgvProductos.DataSource = null;
            dgvProductos.DataSource = productos;
            dgvProductos.Columns["Precio"].DefaultCellStyle.Format = "C2";
        }

        private void LimpiarCampos()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == "" || txtNombre.Text == "" || txtPrecio.Text == "" || txtStock.Text == "")
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            Producto nuevo = new Producto
            {
                Codigo = txtCodigo.Text,
                Nombre = txtNombre.Text,
                Precio = decimal.Parse(txtPrecio.Text),
                Stock = int.Parse(txtStock.Text)
            };

            productos.Add(nuevo);
            MostrarDatos();
            LimpiarCampos();
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Producto producto = productos[e.RowIndex];

                txtCodigo.Text = producto.Codigo;
                txtNombre.Text = producto.Nombre;
                txtPrecio.Text = producto.Precio.ToString();
                txtStock.Text = producto.Stock.ToString();
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un producto.");
                return;
            }

            int indice = dgvProductos.CurrentRow.Index;

            productos[indice].Codigo = txtCodigo.Text;
            productos[indice].Nombre = txtNombre.Text;
            productos[indice].Precio = decimal.Parse(txtPrecio.Text);
            productos[indice].Stock = int.Parse(txtStock.Text);

            MostrarDatos();
            LimpiarCampos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un producto.");
                return;
            }

            int indice = dgvProductos.CurrentRow.Index;

            productos.RemoveAt(indice);
            MostrarDatos();
            LimpiarCampos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            GuardarArchivo();
            Application.Exit();
        }

        private void GuardarArchivo()
        {
            List<string> lineas = new List<string>();

            foreach (Producto p in productos)
            {
                lineas.Add($"{p.Codigo}|{p.Nombre}|{p.Precio}|{p.Stock}");
            }

            File.WriteAllLines(rutaArchivo, lineas);
        }
    }

    public class Producto
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}

