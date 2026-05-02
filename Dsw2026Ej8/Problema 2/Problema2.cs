using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Dsw2026Ej8.Problema_2
{
    internal class Problema2
    {
        public object CrearResumenVenta(long productCode, string productDescription, int quantity, decimal unitPrice)
        {
            var claseAnonima = new
            {
                Code = productCode,
                Description = productDescription,
                Quantity = quantity,
                Total = (quantity <= 0) ? 0 : quantity * unitPrice
            };
            return $"{claseAnonima.Code} {claseAnonima.Description} - {claseAnonima.Total} ";
        }
    }
}
