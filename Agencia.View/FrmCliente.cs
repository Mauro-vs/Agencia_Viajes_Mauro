using Agencia.Controller;
using Agencia.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agencia.View
{
    public partial class FrmCliente : Form
    {
        ClienteAPI ctlr = new Controller.ClienteAPI();
        private Clientes selecClie;

        public FrmCliente()
        {
            InitializeComponent();

            RefreshGrid();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            var nombre = txtNombre.Text;
            var apellido =  txtApellidos.Text;
            var email = txtEmail.Text;

            // Validaciones básicas de requeridos
            if (string.IsNullOrEmpty(nombre) ||
                string.IsNullOrEmpty(apellido) ||
                string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK);
                return;
            }
            ctlr.AgregarCliente(nombre, apellido, email);
            RefreshGrid();
            LimpiarCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            ctlr.EditarCliente(selecClie, txtNombre.Text, txtApellidos.Text, txtEmail.Text);
            RefreshGrid();
            LimpiarCampos();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            ctlr.BorrarCliente(selecClie);
            RefreshGrid();
            LimpiarCampos();
        }

        private void RefreshGrid()
        {
            var list = ctlr.ObtenerClientes();

            dgv.DataSource = null;
            dgv.DataSource = list;

            // Quitar visibilidad de columnas no deseadas
            dgv.Columns["Reservas"].Visible = false;
        }

        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtApellidos.Text = "";
            txtEmail.Text = "";
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Clientes cliente = (Clientes)dgv.Rows[e.RowIndex].DataBoundItem;

            // Guardar el cliente seleccionado para futuras operaciones
            selecClie = cliente;

            // Rellenar los campos de texto con los datos del cliente seleccionado
            txtNombre.Text = cliente.Nombre;
            txtApellidos.Text = cliente.Apellidos;
            txtEmail.Text = cliente.Email;
        }
    }
}
