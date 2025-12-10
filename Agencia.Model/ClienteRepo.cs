using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Agencia.Model
{
    public class ClienteRepo
    {
        private readonly AgenciaViajesEntities db = new AgenciaViajesEntities();

        public List<Clientes> Selecionar()
        {
            return db.Clientes.Include("Reservas").ToList();
        }

        public void Agregar(Clientes cliente)
        {
            db.Clientes.Add(cliente);
            db.SaveChanges();
        }

        public void Editar(Clientes cliente)
        {
            var existingCliente = db.Clientes.Find(cliente.IdCliente);
            if (existingCliente != null)
            {
                existingCliente.Nombre = cliente.Nombre;
                existingCliente.Apellidos = cliente.Apellidos;
                existingCliente.Email = cliente.Email;
                db.SaveChanges();
            }
        }

        public void Borrar(Clientes cliente)
        {
            var existingCliente = db.Clientes.Find(cliente.IdCliente);
            if (existingCliente != null)
            {
                db.Clientes.Remove(existingCliente);
                db.SaveChanges();
            }
        }

        public Clientes SelecionarPorId(int id)
        {
            return db.Clientes.Find(id);
        }
    }
}
