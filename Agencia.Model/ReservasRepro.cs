using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agencia.Model
{
    public class ReservasRepro
    {
        private readonly AgenciaViajesEntities db = new AgenciaViajesEntities();

        public List<Reservas> Selecionar()
        {
            return db.Reservas.Include("Clientes").Include("Viajes").ToList();
        }

        public void Agregar(Reservas reserva)
        {
            db.Reservas.Add(reserva);
            db.SaveChanges();
        }

        public void Editar(Reservas reserva)
        {
            var existingReserva = db.Reservas.Find(reserva.IdReserva);
            if (existingReserva != null)
            {
                existingReserva.IdCliente = reserva.IdCliente;
                existingReserva.IdViaje = reserva.IdViaje;
                existingReserva.FechaReserva = reserva.FechaReserva;
                db.SaveChanges();
            }
        }

        public void Borrar(Reservas reserva)
        {
            var existingReserva = db.Reservas.Find(reserva.IdReserva);
            if (existingReserva != null)
            {
                db.Reservas.Remove(existingReserva);
                db.SaveChanges();
            }
        }

        public Reservas SelecionarPorId(int id)
        {
            return db.Reservas.Find(id);
        }

        public List<Reservas> FiltrarPorCliente(int idCliente)
        {
            return db.Reservas
                     .Include("Clientes")
                     .Include("Viajes")
                     .Where(r => r.IdCliente == idCliente)
                     .ToList();
        }

        public List<Reservas> FiltrarPorViaje(int idViaje)
        {
            return db.Reservas
                     .Include("Clientes")
                     .Include("Viajes")
                     .Where(r => r.IdViaje == idViaje)
                     .ToList();
        }
    }
}
