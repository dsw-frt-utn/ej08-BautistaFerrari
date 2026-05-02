using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Dsw2026Ej8.Problema_3
{
    internal class Problema3
    {
        public object CompararCopias(int originalValue, ref Product product)
        {
            int valorCopia = originalValue;
            valorCopia++;
            Product descripcionProducto = product;
            descripcionProducto.modificar("Descripcion modificada");
            return $"{originalValue}-{valorCopia}-{descripcionProducto}";
        }  
    }
}
