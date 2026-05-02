using Dsw2026Ej8.Problema_5;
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
        }
    }
}
