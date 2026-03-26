using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace VentaGorras.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly List<Producto> _productos = new()
        {
            new Producto(1, "Nike", "Snapback", "Negro",6162, "nike_negra.png"),
            new Producto(2, "Adidas", "Trucker", "Rojo", 6, "adidas_roja.png"),
            new Producto(3, "Puma", "Dad Hat", "Gris", 6, "puma_gris.png")
        };

        public List<Producto> GetAll()
        {
            return _productos;
        }

        public void Add(Producto producto)
        {
            _productos.Add(producto);
        }

        public void remove(Producto producto)
        {
            _productos.Remove(producto);
        }
    }
}

