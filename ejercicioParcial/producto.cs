namespace Proyecto;

public class Producto
{
    private int id;
    private string nombre;
    private decimal precio;
    private int stock;
    private string categoria;

    public int Id { get => id; set => id = value; }
    public string Nombre { get => nombre; set => nombre = value; }
    public decimal Precio { get => precio; set => precio = value; }
    public int Stock { get => stock; set => stock = value; }
    public string Categoria { get => categoria; set => categoria = value; }

    public decimal CalcularValorDelStock()
    {
        return Precio * Stock;
    }

    public bool EvaluarStock()
    {
        if (Stock < 3)
        {
            return true;
        }
        return false;
    }
}

public class ProductosFiltrados
{
    private string nombre;
    private decimal StockTotal;
    private bool NecesitoStock;

    public string Nombre { get => nombre; set => nombre = value; }
    public decimal StockTotal1 { get => StockTotal; set => StockTotal = value; }
    public bool NecesitoStock1 { get => NecesitoStock; set => NecesitoStock = value; }
}


