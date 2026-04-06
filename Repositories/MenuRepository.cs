using UniversityMenuApp.Models;

namespace UniversityMenuApp.Repositories;

public class MenuRepository : IMenuRepository
{
    public IEnumerable<MenuOption> GetMenuOptions()
    {
        return new List<MenuOption>
        {
            new() { Title = "Inicio", Route = "Inicio" },
            new() { Title = "Clientes", Route = "Clientes" },
            new() { Title = "Compras", Route = "Compras" },
            new() { Title = "Inventario", Route = "Inventario" },
            new() { Title = "Producto", Route = "Producto" },
            new() { Title = "Proveedor", Route = "Proveedor" },
            new() { Title = "Ventas", Route = "Ventas" }
        };
    }
}
