using System.Collections.Generic;
using VentaGorras.Models;

namespace VentaGorras.Repositories
{
    public partial class ProveedorRepository : IProveedorRepository
    {
        private readonly List<Proveedor> _proveedores = new()
        {
            new Proveedor(1, "Proveedor Norte"),
            new Proveedor(2, "Proveedor Centro"),
            new Proveedor(3, "Proveedor Sur")
        };

        public List<Proveedor>  GetProveedors()
        {
            return _proveedores;
        }

        public void AddProve(Proveedor proveedor)
        {
            _proveedores.Add(proveedor);
        }

        public void RemoveProve(Proveedor proveedor)
        {
            _proveedores.Remove(proveedor);
        }
    }
}