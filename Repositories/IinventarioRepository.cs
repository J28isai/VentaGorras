using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VentaGorras.Models;

namespace VentaGorras.Repositories
{
    public interface IinventarioRepository
    {
        List<Inventario> GetInventario();
    }
}
