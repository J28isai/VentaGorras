using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ClosedXML.Excel;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using UniversityMenuApp.Models;
using VentaGorras.Repositories;
using System.Windows;

namespace UniversityMenuApp.ViewModels
{
    public partial class ClientesViewModel : ObservableObject
    {
        private readonly IClienteRepository clientesRepo;

        public ClientesViewModel()
        {
            clientesRepo = new ClienteRepository();
            LoadClientes();
        }
        [ObservableProperty]

        public int formid;
        [ObservableProperty]
        private string formNombre = "";

        [ObservableProperty]
        public Cliente? seleccionado;

        public ObservableCollection<Cliente> Clientes { get; } = new();

        [RelayCommand]
        public void Agregar()
        {
            Cliente nuevo = new Cliente(formid, formNombre);

  

            clientesRepo.Addcliente(nuevo);
            Clientes.Add(nuevo);

            formNombre = "";
            formid = 0;
        }

        [RelayCommand]
        public void Borrar()
        {
            if (seleccionado == null)
                return;

            clientesRepo.deletecliente(seleccionado);
            Clientes.Remove(seleccionado);
        }

        private void LoadClientes()
        {
            var lista = clientesRepo.GetAll();
            Clientes.Clear();

            foreach (var item in lista)
                Clientes.Add(item);
        }

        [RelayCommand]
        private void ExportExcel()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                FileName = "Clientes.xlsx"
            };

            if (dialog.ShowDialog() != true)
                return;

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Clientes");

            ws.Cell(1, 1).Value = "Id";
            ws.Cell(1, 2).Value = "Nombre";
            ws.Row(1).Style.Font.Bold = true;

            int row = 2;
            foreach (var x in Clientes)
            {
                ws.Cell(row, 1).Value = x.IdCliente;
                ws.Cell(row, 2).Value = x.NombreCli;
                row++;
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(dialog.FileName);
        }
    }
}