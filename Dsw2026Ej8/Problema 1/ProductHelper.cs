using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema_1
{
    internal partial class ProductHelper 
    {
        public string ObtenerEtiquetaProducto(long code, string description, decimal price)
        {
            return $"[{code}] {description} {Separador} {price:C}";
        }
    }
}
