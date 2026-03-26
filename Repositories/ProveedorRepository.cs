using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UniversityMenuApp.Models;

namespace VentaGorras.Repositories
{
   
        public class ProveedorRepository : IProveedorRepository
        {
            private readonly List<Producto> _productosProveedor = new()
        {
            new Producto(1, "New Era", "Snapback", "Negro",1615, "newera_negra.png"),
            new Producto(2, "Mitchell & Ness", "Trucker", "Rojo", 8361, "mn_roja.png"),
            new Producto(3, "Under Armour", "Dad Hat", "Gris",8361, "ua_gris.png")
        };

            public List<Producto> GetAllProducts()
            {
                return _productosProveedor;
            }

            public void AddProducto(Producto producto)
            {
                _productosProveedor.Add(producto);
            }

            public void RemoveProducto(Producto producto)
            {
                _productosProveedor.Remove(producto);
            }
        }
    }

