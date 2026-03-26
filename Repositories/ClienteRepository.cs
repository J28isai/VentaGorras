using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace VentaGorras.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly List<Cliente> _clientes = new()
        {
            new Cliente(1, "Juan Pérez"),
            new Cliente(2, "María López"),
            new Cliente(3, "Carlos Hernández")
        };

        public List<Cliente> GetAll()
        {
            return _clientes;
        }

        public void Addcliente(Cliente cliente)
        {
            _clientes.Add(cliente);
        }

        public void deletecliente(Cliente cliente)
        {
            _clientes.Remove(cliente);
        }
    }
}
