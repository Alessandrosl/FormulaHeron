
namespace FormulaHeron
{
    public class triangulo
    {
        public double arestas1;

        public double arestas2;

        public double arestas3;


    }
    public class area
    {
        public double calcularArea(double a, double b, double c)
        {
            double s = (a + b + c) / 2;
            double area = (s * (s - a) * (s - b) * (s - c));
            return area;
        }
    }
}
