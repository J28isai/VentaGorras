using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace VentaGorras.Repositories
{
    public interface IProveedorRepository
    {
        List<Producto> GetAllProducts();

        public void AddProducto(Producto producto);
        public void RemoveProducto(Producto producto);
    }
}
