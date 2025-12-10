using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agencia.Model
{
    public class ViajeRepro
    {
        private readonly AgenciaViajesEntities db = new AgenciaViajesEntities();

        public List<Viajes> Selecionar()
        {
            return db.Viajes.Include("Reservas").ToList();
        }

        public void Agregar(Viajes viaje)
        {
            db.Viajes.Add(viaje);
            db.SaveChanges();
        }   

        public void Editar(Viajes viaje)
        {
            var existingViaje = db.Viajes.Find(viaje.IdViaje);
            if (existingViaje != null)
            {
                existingViaje.Destino = viaje.Destino;
                existingViaje.Precio = viaje.Precio;
                existingViaje.PlazasDisponibles = viaje.PlazasDisponibles;
                db.SaveChanges();
            }
        }

        public void Borrar(Viajes viaje)
        {
            var existingViaje = db.Viajes.Find(viaje.IdViaje);
            if (existingViaje != null)
            {
                db.Viajes.Remove(existingViaje);
                db.SaveChanges();
            }
        }

        public Viajes SelecionarPorId(int id)
        {
            return db.Viajes.Find(id);
        }
    }
}
