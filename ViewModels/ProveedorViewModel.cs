using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using VentaGorras.Models;
using VentaGorras.Repositories;

namespace UniversityMenuApp.ViewModels;

public partial class ProveedorViewModel : ObservableObject
{
    private readonly IProveedorRepository proveedorrepo;

    public ProveedorViewModel()
    {
        proveedorrepo = new ProveedorRepository();
        LoadProveedores();
    }

    [ObservableProperty]
    public int formid;

    [ObservableProperty]
    private string nombre = "";

    [ObservableProperty]
    public Proveedor? seleccionado;

    public ObservableCollection<Proveedor> Proveedores { get; } = new();

    [RelayCommand]
    public void Agregar()
    {
        Proveedor nuevo = new Proveedor(formid, nombre);
        proveedorrepo.AddProve(nuevo);
        Proveedores.Add(nuevo);

        formid = 0;
        nombre = "";
    }

    [RelayCommand]
    public void Borrar()
    {
        if (seleccionado == null)
            return;

        proveedorrepo.RemoveProve(seleccionado);
        Proveedores.Remove(seleccionado);
    }

    private void LoadProveedores()
    {
        var lista = proveedorrepo.GetProveedors();
        Proveedores.Clear();

        foreach (var item in lista)
            Proveedores.Add(item);
    }

    [RelayCommand]
    private void ExportExcel()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = "Proveedores.xlsx"
        };

        if (dialog.ShowDialog() != true)
            return;

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Proveedores");

        ws.Cell(1, 1).Value = "Id";
        ws.Cell(1, 2).Value = "Nombre";
        ws.Row(1).Style.Font.Bold = true;

        int row = 2;
        foreach (var x in Proveedores)
        {
            ws.Cell(row, 1).Value = x.IdProveedor;
            ws.Cell(row, 2).Value = x.NombrePv;
            row++;
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(dialog.FileName);
    }
}