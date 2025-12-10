using Agencia.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Agencia.Controller
{
    public class ClienteAPI
    {
        ClienteRepo clienteRepo = new ClienteRepo();
        public List<Clientes> ObtenerClientes()
        {
            try
            {
                return clienteRepo.Selecionar();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener clientes: " + ex.Message);
            }
        }

        // METODO DE AGREGAR CLIENTE
        public void AgregarCliente(String nombre, String apellido, String correo )
        {
            var nom = nombre;
            var apell = apellido;
            var email = correo;

            // Validación de formato de email 

            // ^ inicio de la cadena
            // [^@\s]+ uno o más caracteres que no sean @ o espacio 
            // @ el símbolo @ 
            // [^@\s]+ uno o más caracteres que no sean @ o espacio 
            // \. un punto literal 
            // [^@\s]+ uno o más caracteres que no sean @ o espacio 
            // $ fin de la cadena
            var emailFormato = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
            if (!emailFormato.IsMatch(email))
            {
                MessageBox.Show("El correo electrónico no tiene un formato válido.", "Error", MessageBoxButtons.OK);
                return;
            }

            // Validacion de duplicados por email
            var emailDuplicado = ObtenerClientes() ?? new List<Clientes>();
            if (emailDuplicado.Any(c => string.Equals(c.Email?.Trim(), email)))
            {
                MessageBox.Show("Ya existe un cliente con este correo electrónico.", "Error", MessageBoxButtons.OK);
                return;
            }

            // Crear y guardar
            var newClie = new Clientes
            {
                Nombre = nom,
                Apellidos = apell,
                Email = email
            };

            try
            {
                clienteRepo.Agregar(newClie);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al agregar el cliente: " + ex.Message, "Error", MessageBoxButtons.OK);
            }
        }

        // METODO DE EDITAR CLIENTE

        public void EditarCliente(Clientes cliente, String nom, String apell, String correo)
        {
            try
            {
                if (cliente == null)
                {
                    MessageBox.Show("Datos de cliente inválidos.");
                    return;
                }

                var nombre = nom;
                var apellidos = apell;
                var email = correo;

                // Validación de formato de email
                var emailFormato = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
                if (!emailFormato.IsMatch(email))
                {
                    MessageBox.Show("El correo electrónico no tiene un formato válido.", "Error", MessageBoxButtons.OK);
                    return;
                }

                // Obtener cliente existente
                var clieExistente = clienteRepo.SelecionarPorId(cliente.IdCliente);
                if (clieExistente == null)
                {
                    MessageBox.Show("El cliente no existe.");
                    return;
                }


                // Actualizar y guardar
                clieExistente.Nombre = nombre;
                clieExistente.Apellidos = apellidos;
                clieExistente.Email = email;

                clienteRepo.Editar(clieExistente);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al editar el cliente: " + ex.Message, "Error", MessageBoxButtons.OK);
            }
        }

        public void BorrarCliente(Clientes clientes)
        {
            try
            {
                if (MessageBox.Show("¿Está seguro de que desea borrar este viaje?", "Confirmar Borrado", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    var clieExistente = clienteRepo.SelecionarPorId(clientes.IdCliente);
                    if (clieExistente != null)
                    {
                        clienteRepo.Borrar(clieExistente);
                    }
                    else
                    {
                        MessageBox.Show("El viaje no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al borrar el cliente: " + ex.Message, "Error", MessageBoxButtons.OK);
            }
        }
    }
}