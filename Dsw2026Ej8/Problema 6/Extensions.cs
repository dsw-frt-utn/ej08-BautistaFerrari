using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Dsw2026Ej8.Problema_6
{
    public static class Extensions
    {
        public static string ToProductCode (this string? code)
        {
            if (code == "") code = null;
            if (code == null) return "SIN-CODIGO";
            else
            {
                string codEspacio = code.Trim();
                string codMayus = codEspacio.ToUpper();
                string codGuion = codMayus.Replace(" ", "-");
                return codGuion;
            }
        }
    }
}
