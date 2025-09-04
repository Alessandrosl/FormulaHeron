using System;

namespace FormulaHeron
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*triangulo t = new triangulo();

            Console.WriteLine("Digite o valor da primeira aresta do triângulo:");
            t.arestas1 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Digite o valor da segunda aresta do triângulo:");
            t.arestas2 = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine("Digite o valor da terceira aresta do triângulo:");
            t.arestas3 = Convert.ToDouble(Console.ReadLine());

            area a = new area();
            double areaTriangulo = a.calcularArea(t.arestas1, t.arestas2, t.arestas3);
            Console.WriteLine($"A área do triângulo é: {areaTriangulo}");





            Console.WriteLine();

            Console.ReadKey();*/

            circulo c = new circulo();
            Console.WriteLine("Digite o valor do raio do círculo:");
            c.raio = Convert.ToDouble(Console.ReadLine());

            double areaCirculo = c.calcularAreaCirculo(c.raio);
            Console.WriteLine($"A área do círculo é: {areaCirculo}");

            Console.WriteLine();

            Console.ReadKey();








        }
    }
}
