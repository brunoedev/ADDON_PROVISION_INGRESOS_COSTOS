using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormSistemaCore.dao;

namespace WinFormSistemaCore
{
    public partial class FormConsulta : Form
    {
        private Vehiculo vehiculoDAO;

        public FormConsulta()
        {
            InitializeComponent();
            vehiculoDAO = new Vehiculo();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var listaVehiculos = vehiculoDAO.obtenerVehiculos(txtURL.Text);
                dgvListaResultado.DataSource = listaVehiculos;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
