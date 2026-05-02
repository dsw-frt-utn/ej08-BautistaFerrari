using Dsw2026Ej8.Problema_5;
using Dsw2026Ej8.Problema_6;
namespace Dsw2026Ej8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            var p5 = new Problema5();
            var r1 = new Sale.RetailSale() { importe = 1000m};
            var r2 = new Sale.WholesaleSale() { importe = 1000m };
            decimal totalRetail = p5.ObtenerImporteFinal(r1);
            decimal totalWholesale = p5.ObtenerImporteFinal(r2);
            Console.WriteLine($"Retail: {totalRetail:C}");
            Console.WriteLine($"Wholesale: {totalWholesale:C}");

            var p6 = new Problema6();
            Console.WriteLine(p6.NormalizarCodigoProducto("absd 345 gfl"));
            Console.WriteLine(p6.NormalizarCodigoProducto(""));
            Console.WriteLine(p6.NormalizarCodigoProducto("null"));
        }
    }
}
