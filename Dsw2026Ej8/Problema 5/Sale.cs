using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Dsw2026Ej8.Problema_5
{
    internal class Sale
    {
        public decimal importe { get; set; }

        public Sale() { }
        public virtual decimal CalculateTotal()
        {
            return importe;
        }
        public class RetailSale : Sale
        {
            public override decimal CalculateTotal() 
            {
                return importe;
            }
        }
        public class WholesaleSale : Sale
        {
            public override decimal CalculateTotal()
            {
                return importe * 0.9M;
            }
        }
    }
}
