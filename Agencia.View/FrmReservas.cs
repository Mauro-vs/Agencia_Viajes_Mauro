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
    public partial class FrmReservas : Form
    {
        ReservasAPI ctlr = new Controller.ReservasAPI();
        private Reservas selecReserva;
        public FrmReservas()
        {
            InitializeComponent();
            RefreshGrid();
            ActualizarComboBoxes();

            // Asignar la fecha de hoy al inicio
            dateTimePicker1.Value = DateTime.Now;
        }

        // COMBOBOX EVENTS
        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void cmbViaje_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void cmbFiltrado_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // DATETIMEPICKER EVENT
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
        }

        // CHECKBOX EVENTS
        private void cbCliente_CheckedChanged(object sender, EventArgs e)
        {
            if (cbCliente.Checked)
            {
                cbViaje.Checked = false;

                using (var db = new AgenciaViajesEntities())
                {
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;

                    // Actualizar cmbFiltrado a clientes
                    cmbFiltrado.DataSource = null;
                    cmbFiltrado.DataSource = db.Clientes.ToList();
                    cmbFiltrado.DisplayMember = "Nombre";
                    cmbFiltrado.ValueMember = "IdCliente";
                }
            }
        }

        private void cbViaje_CheckedChanged(object sender, EventArgs e)
        {
            if (cbViaje.Checked)
            {
                cbCliente.Checked = false;

                using (var db = new AgenciaViajesEntities())
                {
                    db.Configuration.LazyLoadingEnabled = false;
                    db.Configuration.ProxyCreationEnabled = false;
                    // Actualizar cmbFiltrado a viajes
                    cmbFiltrado.DataSource = null;
                    cmbFiltrado.DataSource = db.Viajes.ToList();
                    cmbFiltrado.DisplayMember = "Destino";
                    cmbFiltrado.ValueMember = "IdViaje";
                }
            }
        }

        // BUTTONS EVENTS
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            Clientes clie = (Clientes)cmbCliente.SelectedItem;
            Viajes viaje = (Viajes)cmbViaje.SelectedItem;
            DateTime fechaReserva = dateTimePicker1.Value;

            ctlr.AgregarReserva(clie, viaje, fechaReserva);
            RefreshGrid();
            LimpiarCampos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            Clientes clie = (Clientes)cmbCliente.SelectedItem;
            Viajes viaje = (Viajes)cmbViaje.SelectedItem;
            DateTime fechaReserva = dateTimePicker1.Value;

            ctlr.EditarReserva(selecReserva, clie, viaje, fechaReserva);
            RefreshGrid();
            LimpiarCampos();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            ctlr.BorrarReserva(selecReserva);
            RefreshGrid();
            LimpiarCampos();
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            if (cbCliente.Checked == true)
            {
                Clientes clie = (Clientes)cmbFiltrado.SelectedItem;
                var list = ctlr.FiltrarReservasPorCliente(clie);
                dgv.DataSource = null;
                dgv.DataSource = list;

                // Quitar visibilidad de columnas no deseadas
                dgv.Columns["IdCliente"].Visible = false;
                dgv.Columns["IdViaje"].Visible = false;
            }
            else if (cbViaje.Checked == true)
            {
                Viajes viaje = (Viajes)cmbFiltrado.SelectedItem;
                var list = ctlr.FiltrarReservasPorViaje(viaje);
                dgv.DataSource = null;
                dgv.DataSource = list;

                // Quitar visibilidad de columnas no deseadas
                dgv.Columns["IdCliente"].Visible = false;
                dgv.Columns["IdViaje"].Visible = false;
            }
            else
            {
                RefreshGrid();
            }
        }
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            RefreshGrid();
            LimpiarCampos();

            cmbFiltrado.SelectedIndex = -1;
            cbCliente.Checked = false;
            cbViaje.Checked = false;
        }

        // METODOS AUXILIARES
        private void RefreshGrid()
        {
            var list = ctlr.ObtenerReservas();

            dgv.DataSource = null;
            dgv.DataSource = list;

            // Quitar visibilidad de columnas no deseadas
            dgv.Columns["Clientes"].Visible = false;
            dgv.Columns["Viajes"].Visible = false;
        }

        private void LimpiarCampos()
        {
            cmbCliente.SelectedIndex = -1;
            cmbViaje.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Reservas reserva = (Reservas)dgv.Rows[e.RowIndex].DataBoundItem;

            // Guardar el cliente seleccionado para futuras operaciones
            selecReserva = reserva;

            // Rellenar los campos de texto con los datos del cliente seleccionado
            cmbCliente.SelectedItem = reserva.Clientes;
            cmbViaje.SelectedItem = reserva.Viajes;
            dateTimePicker1.Value = reserva.FechaReserva;
        }

        private void ActualizarComboBoxes()
        {
            using (var db = new AgenciaViajesEntities())
            {
                db.Configuration.LazyLoadingEnabled = false;
                db.Configuration.ProxyCreationEnabled = false;

                // Actualizar cmbCliente
                cmbCliente.DataSource = null;
                cmbCliente.DataSource = db.Clientes.ToList();
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "IdCliente";

                // Actualizar cmbViaje
                cmbViaje.DataSource = null;
                cmbViaje.DataSource = db.Viajes.ToList();
                cmbViaje.DisplayMember = "Destino";
                cmbViaje.ValueMember = "IdViaje";
            }
        }
    }
}
