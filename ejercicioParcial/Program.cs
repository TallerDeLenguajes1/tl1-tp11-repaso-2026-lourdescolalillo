using Proyecto;
using System.IO;

class Program
{
    static void Main()
    {
        Console.WriteLine("INICIANDO LECTURA DEL ARCHIVO JSON");
        AccesoDatos Datos = new AccesoDatos();
        List<Producto> productos2 = Datos.leerArchivoJson();
        if (productos2 != null)
        {
            Console.WriteLine("lista de productos cargada con exito");
            foreach (var prod in productos2)
            {
                Console.WriteLine($"ID: {prod.Id} | Nombre: {prod.Nombre}");
                Console.WriteLine($"Precio: {prod.Precio} | Stock: {prod.Stock}");
                Console.WriteLine();
                decimal StockTotal = prod.CalcularValorDelStock();
                bool NecesitoStock = prod.EvaluarStock();
                Console.WriteLine($"valor total del stock: ${StockTotal}");
                Console.WriteLine($"se necesita reposicion de stock?: {(NecesitoStock ? "SI" : "NO")}");
                Console.WriteLine("\n-------------------------------");
            }

            Console.WriteLine("\n NUEVO REPORTE");
            Datos.generarReporteJson(productos2);
            Console.WriteLine("Archivo creado con exito");
        }
        else
        {
            Console.WriteLine("error. no se cargaron los productos");
        }

    }
}
