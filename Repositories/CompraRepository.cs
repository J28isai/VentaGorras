using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace VentaGorras.Repositories
{
    public class CompraRepository : IComprasRepository
    {
        private readonly List<Compra> _compras = new()
        {
            new Compra(1,1,1, "Compra de gorras negras", 20,812),
            new Compra(2, 2, 2, "Compra de gorras rojas",  15, 1615),
            new Compra(3, 3, 3, "Compra de gorras azules", 10, 150)
        };

        public List<Compra> GetCompras()
        {
            return _compras;
        }

        public void addcompra(Compra compra)
        {
            _compras.Add(compra);
        }

        public void removecompra(Compra compra)
        {
            _compras.Remove(compra);
        }
    }
}
