using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace VentaGorras.Repositories
{
    public interface IClienteRepository
    {
        List<Cliente> GetAll();

        public void Addcliente(Cliente cliente);

        public void deletecliente(Cliente cliente);
    }
}
