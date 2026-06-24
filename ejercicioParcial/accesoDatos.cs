using System.Text.Json;
using Proyecto;
using System.IO;

public class AccesoDatos
{
    public List<Producto>? leerArchivoJson()
    {
        string productoJson = File.ReadAllText("productos1.json");
        List<Producto> productos = JsonSerializer.Deserialize<List<Producto>>(productoJson);
        return productos;
    }

    public void generarReporteJson(List<Producto> listaOriginal)
    {
        List<ProductosFiltrados> listaFiltrada = new List<ProductosFiltrados>();
        foreach (var prod in listaOriginal)
        {
            ProductosFiltrados pf = new ProductosFiltrados();
            pf.Nombre = prod.Nombre;
            pf.StockTotal1 = prod.CalcularValorDelStock();
            pf.NecesitoStock1 = prod.EvaluarStock();
            listaFiltrada.Add(pf);
        }
        string jsonReporte = JsonSerializer.Serialize(listaFiltrada);
        File.WriteAllText("Reporte.json", jsonReporte);
    }
}
