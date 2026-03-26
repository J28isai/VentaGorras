using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace VentaGorras.Repositories
{
    public interface IProductoRepository
    {
      List<Producto> GetAll();

    public void Add(Producto producto);
    public void remove(Producto producto);
    }
}
