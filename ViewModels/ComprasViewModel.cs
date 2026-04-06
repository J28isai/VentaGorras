using ClosedXML.Excel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using UniversityMenuApp.Models;
using VentaGorras.Repositories;

namespace UniversityMenuApp.ViewModels;

public partial class ComprasViewModel : ObservableObject
{
    private readonly IComprasRepository comprasrepo;

    public ComprasViewModel()
    {
        comprasrepo = new CompraRepository();
        LoadClientes();
    }
    [ObservableProperty]public int formid;
    [ObservableProperty] public int formidpr;
    [ObservableProperty] public int formidpv;
    [ObservableProperty]private string desc = "";
    [ObservableProperty]public string nombre;
    [ObservableProperty]private int cant;
    [ObservableProperty] public int cost;
    [ObservableProperty]public Compra? seleccionado;

    public ObservableCollection<Compra> Compras { get; } = new();

    [RelayCommand]
    public void Agregar()
    {
        Compra nuevo = new Compra(formid,formidpr,formidpv, desc,cant,cost);

        comprasrepo.addcompra(nuevo);
        Compras.Add(nuevo);

        formid = 0;
        desc = "";
        nombre = "";
        cant = 0;
        cost = 0;
    }

    [RelayCommand]
    public void Borrar()
    {
        if (seleccionado == null)
            return;

        comprasrepo.removecompra(seleccionado);
        Compras.Remove(seleccionado);
    }

    private void LoadClientes()
    {
        var lista = comprasrepo.GetCompras();
        Compras.Clear();

        foreach (var item in lista)
            Compras.Add(item);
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
        var ws = wb.Worksheets.Add("Compras");

        ws.Cell(1, 1).Value = "Id";
        ws.Cell(1, 2).Value = "Nombre";
        ws.Row(1).Style.Font.Bold = true;

        int row = 2;
        foreach (var x in Compras)
        {
            ws.Cell(row, 1).Value = x.IdCompra;
            ws.Cell(row, 2).Value = x.Descripcion;
            ws.Cell(row, 4).Value = x.Cost;
            ws.Cell(row, 5).Value = x.Cantidad;
            row++;
        }

        ws.Columns().AdjustToContents();
        wb.SaveAs(dialog.FileName);
    }
}

