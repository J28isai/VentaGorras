using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;
using VentaGorras.Models;

namespace VentaGorras.Repositories
{
    public interface IProveedorRepository
    {
        List<Proveedor> GetProveedors();

        public void AddProve(Proveedor proveedor);
        public void RemoveProve(Proveedor proveedor);
    }
}
