using Agencia.Controller;
using Agencia.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agencia.View
{
    public partial class FrmViajes : Form
    {
        ViajesAPI ctlr = new Controller.ViajesAPI();
        private Viajes selecViaje;

        public FrmViajes()
        {
            InitializeComponent();

            RefreshGrid();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string destino = txtDestino.Text;
            decimal precio;
            int plazas;

            // Validar y convertir precio
            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Por favor, ingrese un precio válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar y convertir plazas
            if (!int.TryParse(txtPlazas.Text, out plazas))
            {
                MessageBox.Show("Por favor, ingrese un número válido de plazas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ctlr.AgregarViaje(destino, precio, plazas);
            RefreshGrid();
            LimpiarCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            string destino = txtDestino.Text;
            decimal precio;
            int plazas;

            // Validar y convertir precio
            if (!decimal.TryParse(txtPrecio.Text, out precio))
            {
                MessageBox.Show("Por favor, ingrese un precio válido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validar y convertir plazas
            if (!int.TryParse(txtPlazas.Text, out plazas))
            {
                MessageBox.Show("Por favor, ingrese un número válido de plazas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ctlr.EditarViaje(selecViaje, destino, precio, plazas);
            RefreshGrid();
            LimpiarCampos();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            ctlr.BorrarViaje(selecViaje);
            RefreshGrid();
            LimpiarCampos();
        }

        private void RefreshGrid()
        {
            var list = ctlr.ObtenerViajes();

            dgv.DataSource = null;
            dgv.DataSource = list;

            // Quitar visibilidad de columnas no deseadas
            dgv.Columns["Reservas"].Visible = false;
        }

        private void LimpiarCampos()
        {
            txtDestino.Text = "";
            txtPrecio.Text = "";
            txtPlazas.Text = "";
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Viajes viaje = (Viajes)dgv.Rows[e.RowIndex].DataBoundItem;

            // Guardar el cliente seleccionado para futuras operaciones
            selecViaje = viaje;

            // Rellenar los campos de texto con los datos del cliente seleccionado
            txtDestino.Text = viaje.Destino;
            txtPrecio.Text = viaje.Precio.ToString();
            txtPlazas.Text = viaje.PlazasDisponibles.ToString();
        }
    }
}
