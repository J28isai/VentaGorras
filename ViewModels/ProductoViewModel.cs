using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using UniversityMenuApp.Models;
using VentaGorras.Repositories;

namespace UniversityMenuApp.ViewModels;

public partial class ProductoViewModel : ObservableObject
{
    private readonly IProductoRepository productorepo;

    public ProductoViewModel()
    {
        productorepo = new ProductoRepository();
        LoadProductos();
    }

    [ObservableProperty]
    public int formid;

    [ObservableProperty]
    private string marca = "";

    [ObservableProperty]
    private string tipo = "";

    [ObservableProperty]
    private string color = "";

    [ObservableProperty]
    private double precio;

    [ObservableProperty]
    private string foto = "";

    [ObservableProperty]
    public Producto? seleccionado;

    public ObservableCollection<Producto> Productos { get; } = new();

    [RelayCommand]
    public void Agregar()
    {
        Producto nuevo = new Producto(formid, marca, tipo, color,precio, foto);
        productorepo.Add(nuevo);
        Productos.Add(nuevo);

        formid = 0;
        marca = "";
        tipo = "";
        precio = 0.0;
        color = "";
        foto = "";
    }

    [RelayCommand]
    public void Borrar()
    {
        if (seleccionado == null)
            return;

        productorepo.remove(seleccionado);
        Productos.Remove(seleccionado);
    }

    private void LoadProductos()
    {
        var lista = productorepo.GetAll();
        Productos.Clear();

        foreach (var item in lista)
            Productos.Add(item);
    }

    [RelayCommand]
    private void ExportExcel()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            FileName = "Productos.xlsx"
        };

        if (dialog.ShowDialog() != true)
            return;

        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Productos");

        ws.Cell(1, 1).Value = "Id";
        ws.Cell(1, 2).Value = "Marca";
        ws.Cell(1, 3).Value = "Tipo";
        ws.Cell(1, 4).Value = "Color";
        ws.Cell(1, 5).Value = "Foto";
        ws.Row(1).Style.Font.Bold = true;

        int row = 2;
        foreach (var x in Productos)
        {
            ws.Cell(row, 1).Value = x.IdProducto;
            ws.Cell(row, 2).Value = x.Marca;
            ws.Cell(row, 3).Value = x.Tipo;
            ws.Cell(row, 4).Value = x.Color;
            ws.Cell(row, 5).Value = x.Foto;
            row++;
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(dialog.FileName);
    }
}