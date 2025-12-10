using Agencia.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace Agencia.Controller
{
    public class ReservasAPI
    {
        ReservasRepro resRepro = new ReservasRepro();
        ViajeRepro viajeRepro = new ViajeRepro();
        public List<Reservas> ObtenerReservas()
        {
            try
            {
                return resRepro.Selecionar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener clientes: " + ex.Message);
            }
        }

        public void AgregarReserva(Clientes cliente, Viajes viaje, DateTime fechaReserva)
        {
            // Validaciones
            if (cliente == null || viaje == null)
            {
                MessageBox.Show("Por favor, seleccione un cliente y un viaje válidos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validación de la fecha de reserva
            if (fechaReserva == default(DateTime))
            {
                MessageBox.Show("La fecha de reserva no es válida.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validación de la fecha de reserva
            if (fechaReserva.Date < DateTime.Today)
            {
                MessageBox.Show("La fecha de reserva no puede ser anterior a hoy.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar plazas disponibles
            if (viaje.PlazasDisponibles == 0)
            {
                MessageBox.Show("No hay plazas disponibles para este viaje.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Reservas nuevaReserva = new Reservas
                {
                    IdCliente = cliente.IdCliente,
                    IdViaje = viaje.IdViaje,
                    FechaReserva = fechaReserva
                };

                // Decrementar las plazas disponibles al agregar una reserva
                var viajeRelacionado = viajeRepro.SelecionarPorId(viaje.IdViaje);
                if (viajeRelacionado != null)
                {
                    if (viajeRelacionado.PlazasDisponibles <= 0)
                    {
                        MessageBox.Show("No hay plazas disponibles para este viaje.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    viajeRelacionado.PlazasDisponibles -= 1;
                    viajeRepro.Editar(viajeRelacionado);
                }

                resRepro.Agregar(nuevaReserva);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar la reserva: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void EditarReserva(Reservas reserva, Clientes cliente, Viajes viaje, DateTime fechaReserva)
        {
            // Validaciones
            if (reserva == null || cliente == null || viaje == null)
            {
                MessageBox.Show("Por favor, seleccione una reserva, un cliente y un viaje válidos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validación de la fecha de reserva
            if (fechaReserva == default(DateTime))
            {
                MessageBox.Show("La fecha de reserva no es válida.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validación de la fecha de reserva
            if (fechaReserva.Date < DateTime.Today)
            {
                MessageBox.Show("La fecha de reserva no puede ser anterior a hoy.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar plazas disponibles si se cambia el viaje
            if (viaje.PlazasDisponibles == 0)
            {
                MessageBox.Show("No hay plazas disponibles para este viaje.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var reservaExistente = resRepro.SelecionarPorId(reserva.IdReserva);
                if (reservaExistente != null)
                {
                    reservaExistente.IdCliente = cliente.IdCliente;
                    reservaExistente.IdViaje = viaje.IdViaje;
                    reservaExistente.FechaReserva = fechaReserva;
                    
                    resRepro.Editar(reservaExistente);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al editar la reserva: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void BorrarReserva(Reservas reserva)
        {
            if (reserva == null)
            {
                MessageBox.Show("Por favor, seleccione una reserva válida para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var reservaExistente = resRepro.SelecionarPorId(reserva.IdReserva);
                if (reservaExistente != null)
                {
                    resRepro.Borrar(reservaExistente);

                    // Incrementar las plazas disponibles al borrar una reserva
                    var viajeRelacionado = viajeRepro.SelecionarPorId(reservaExistente.IdViaje);
                    if (viajeRelacionado != null)
                    {
                        viajeRelacionado.PlazasDisponibles += 1;
                        viajeRepro.Editar(viajeRelacionado);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al borrar la reserva: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public List<Reservas> FiltrarReservasPorCliente(Clientes clie)
        {
            try
            {
                List<Reservas> reservasFiltradas = resRepro.FiltrarPorCliente(clie.IdCliente);

                return reservasFiltradas;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar las reservas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Reservas>();
            }
        }

        public List<Reservas> FiltrarReservasPorViaje(Viajes viaje)
        {
            try
            {
                List<Reservas> reservasFiltradas = resRepro.FiltrarPorViaje(viaje.IdViaje);
                return reservasFiltradas;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar las reservas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<Reservas>();
            }
        }
    }
}
