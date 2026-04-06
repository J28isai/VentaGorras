using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;
using VentaGorras.Models;
using VentaGorras.Repositories;

namespace UniversityMenuApp.Services
    {
        public class InventarioService : IinventarioRepository
        {
            private readonly IComprasRepository compraRepo;
            private readonly IProductoRepository productoRepo;
            private readonly IProveedorRepository proveedorRepo;

            public InventarioService(
                IComprasRepository compraRepo,
                IProductoRepository productoRepo,
                IProveedorRepository proveedorRepo)
            {
                this.compraRepo = compraRepo;
                this.productoRepo = productoRepo;
                this.proveedorRepo = proveedorRepo;
            }

            public List<Inventario> GetInventario()
            {
                var compras = compraRepo.GetCompras();
                var productos = productoRepo.GetAll();
                var proveedores = proveedorRepo.GetProveedors();

                var resultado = (
                    from compra in compras
                    join producto in productos on compra.IdProducto equals producto.IdProducto
                    join proveedor in proveedores on compra.IdProveedor equals proveedor.IdProveedor
                    select new Inventario
                    {
                        IdCompra = compra.IdCompra,
                        IdProducto = producto.IdProducto,
                        Marca = producto.Marca,
                        Tipo = producto.Tipo,
                        Color = producto.Color,
                        Cantidad = compra.Cantidad,
                        Cost = compra.Cost,
                        PrecioV = producto.PrecioV,
                        IdProveedor = proveedor.IdProveedor
                    }
                ).ToList();

                return resultado;
            }
        }
    }


