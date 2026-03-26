using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace VentaGorras.Repositories
{
    public interface IComprasRepository
    {
        List<Compra> GetCompras();

        public void addcompra(Compra compra);
        public void removecompra(Compra compra);
    }
}
