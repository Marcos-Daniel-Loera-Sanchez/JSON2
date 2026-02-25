using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace JSON
{
    public partial class Form1 : Form
    {
        public class Estudiante
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Carrera { get; set; }
        }
        private BindingSource bindingSource = new BindingSource();
        private List<Estudiante> lista = new List<Estudiante>();
        private string rutaArchivoActual = "";
        public Form1()
        {
            InitializeComponent();
            dataGridView1.AllowUserToAddRows = false;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivos JSON (*.json)|*.json";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivoActual = sfd.FileName;

                lista = new List<Estudiante>
        {
            new Estudiante { Id = 1, Nombre = "Marcos", Carrera = "Sistemas" }
        };

                GuardarJSON(rutaArchivoActual);
                CargarEnGrid();

                MessageBox.Show("Archivo JSON creado correctamente.");
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Archivos JSON (*.json)|*.json";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                rutaArchivoActual = ofd.FileName;

                string json = File.ReadAllText(rutaArchivoActual);
                lista = JsonSerializer.Deserialize<List<Estudiante>>(json);

                CargarEnGrid();
            }
        }
        private void CargarEnGrid()
        {
            bindingSource.DataSource = null;
            bindingSource.DataSource = lista;
            dataGridView1.DataSource = bindingSource;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            lista.Add(new Estudiante());
            CargarEnGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                lista.RemoveAt(dataGridView1.CurrentRow.Index);
                CargarEnGrid();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(rutaArchivoActual))
            {
                MessageBox.Show("No hay archivo cargado.");
                return;
            }

            GuardarJSON(rutaArchivoActual);
            MessageBox.Show("Cambios guardados correctamente.");
        }
        private void GuardarJSON(string ruta)
        {
            var opciones = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(lista, opciones);
            File.WriteAllText(ruta, json);
        }
    }
}
