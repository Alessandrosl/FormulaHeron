using System;
namespace FormulaHeron
{
    internal class circulo
    {
        public double raio;

        public double calcularAreaCirculo(double r)
        {
            double area = Math.PI * r * r;
            return area;
        }
    }
}
