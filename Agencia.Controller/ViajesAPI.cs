using Agencia.Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlTypes;
using System.Linq;
using System.Windows.Forms;

namespace Agencia.Controller
{
    public class ViajesAPI
    {
        ViajeRepro viajeRepro = new ViajeRepro();
        public List<Viajes> ObtenerViajes()
        {
            try
            {
                return viajeRepro.Selecionar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener clientes: " + ex.Message);
            }
        }

        public void AgregarViaje(string destino, decimal precio, int plazas)
        {
            string dest = destino;
            decimal prec = precio;
            int plazasDispo = plazas;

            // Validaciones
            if (string.IsNullOrWhiteSpace(dest) || 
                string.IsNullOrWhiteSpace(precio.ToString()) ||
                string.IsNullOrWhiteSpace(plazas.ToString()))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (prec <= 0)
            {
                MessageBox.Show("El precio debe ser mayor que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (plazasDispo < 0)
            {
                MessageBox.Show("Las plazas no pueden ser negativas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var nuevoViaje = new Viajes
                {
                    Destino = dest,
                    Precio = prec,
                    PlazasDisponibles = plazasDispo
                };

                viajeRepro.Agregar(nuevoViaje);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar viaje: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void EditarViaje(Viajes viajes, string destino, decimal precio, int plazas)
        {
            string dest = destino;
            decimal prec = precio;
            int plazasDispo = plazas;

            // Validaciones
            if (prec <= 0)
            {
                MessageBox.Show("El precio debe ser mayor que 0.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (plazasDispo < 0)
            {
                MessageBox.Show("Las plazas no pueden ser negativas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var viajeExistente = viajeRepro.Selecionar().FirstOrDefault(v => v.IdViaje == viajes.IdViaje);
                if (viajeExistente != null)
                {
                    viajeExistente.Destino = dest;
                    viajeExistente.Precio = prec;
                    viajeExistente.PlazasDisponibles = plazasDispo;
                   
                    viajeRepro.Editar(viajeExistente);
                }
                else
                {
                    MessageBox.Show("El viaje no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al editar viaje: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void BorrarViaje(Viajes viajes)
        {
            try
            {
                if (MessageBox.Show("¿Está seguro de que desea borrar este viaje?", "Confirmar Borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var viajeExistente = viajeRepro.Selecionar().FirstOrDefault(v => v.IdViaje == viajes.IdViaje);
                    if (viajeExistente != null)
                    {
                        viajeRepro.Borrar(viajeExistente);
                    }
                    else
                    {
                        MessageBox.Show("El viaje no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al borrar viaje: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
