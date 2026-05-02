using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema_3
{
    internal class Product
    {
        public Product()
        {
        }
        private string _description = "Descripcion";
        public string GetDescription() => _description;
        public void modificar(string nuevaDesc)
        {
            this._description = nuevaDesc;
        }
    }
}
