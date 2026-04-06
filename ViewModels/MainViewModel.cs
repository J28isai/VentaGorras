using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;

namespace UniversityMenuApp.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IMenuRepository _menuRepository;

    public ObservableCollection<MenuOption> MenuOptions { get; } = new();

    [ObservableProperty]
    private object? currentViewModel;

    public MainViewModel(IMenuRepository menuRepository)
    {
        _menuRepository = menuRepository;

        foreach (var option in _menuRepository.GetMenuOptions())
            MenuOptions.Add(option);

        CurrentViewModel = new InicioViewModel();
    }

    [RelayCommand]
    private void Navigate(MenuOption? option)
    {
        if (option is null) return;

        CurrentViewModel = option.Route switch
        {
            "Inicio" => new InicioViewModel(),
            "Clientes" => new ClientesViewModel(),
            "Compras" => new ComprasViewModel(),
            "Inventario" => new InventarioViewModel(),
            "Producto" => new ProductoViewModel(),
            "Ventas" => new VentasViewModel(),
            "Proveedor" => new ProveedorViewModel(),


            _ => new InicioViewModel()
        };
    }
}
