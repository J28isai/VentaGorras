using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;
using UniversityMenuApp.Models;
using UniversityMenuApp.Repositories;
using UniversityMenuApp.Services;
using VentaGorras.Models;
using VentaGorras.Repositories;

namespace UniversityMenuApp.ViewModels
{
    public partial class InventarioViewModel : ObservableObject
    {
        private readonly IinventarioRepository inventarioRepo;

        public InventarioViewModel()
        {
            inventarioRepo = new InventarioService(
                new CompraRepository(),
                new ProductoRepository(),
                new ProveedorRepository()
            );

            LoadInventario();
        }

        [ObservableProperty]
        private Inventario? seleccionado;

        public ObservableCollection<Inventario> Inventarios { get; } = new();

        [RelayCommand]
        public void Recargar()
        {
            LoadInventario();
        }

        private void LoadInventario()
        {
            var lista = inventarioRepo.GetInventario();

            Inventarios.Clear();

            foreach (var item in lista)
                Inventarios.Add(item);
        }
    }
}