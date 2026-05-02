using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema_4
{
    internal class Problema4
    {
        public double CalcularPromedio(int? nota1, int? nota2, int? nota3)
        {
            double sumaNotas = 0;
            int cantNotas = 0;
            int?[] notas = {nota1, nota2, nota3};
            for (int i = 0; i < notas.Length; i++) 
            {
                if (notas[i].HasValue)
                {
                    if (notas[i].Value >= 0 && notas[i].Value <= 10)
                    {
                        sumaNotas += notas[i].Value;
                        cantNotas++;
                    }
                }
            }
            if (cantNotas == 0) return 0;
            return sumaNotas / cantNotas;

        }
    }
}
