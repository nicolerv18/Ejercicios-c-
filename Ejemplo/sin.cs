using System;

namespace ejemploSinOpenClosed
{
    public class Figura
    {
        public string Tipo;
        public double Base;
        public double Altura;
        public double Radio;

        public Figura(string tipo, double baseFigura = 0, double altura = 0, double radio = 0)
        {
            Tipo = tipo;
            Base = baseFigura;
            Altura = altura;
            Radio = radio;
        }

        public double CalcularArea()
        {
            double area = 0;

            if (Tipo == "circulo")
            {
                area = Math.PI * Radio * Radio;
            }
            else if (Tipo == "rectangulo")
            {
                area = Base * Altura;
            }else
            {
                Console.WriteLine("Tipo de figura no reconocido.");
            }

            return area;
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            Figura circulo = new Figura("circulo", radio: 3);
            Console.WriteLine("Área del círculo: " + circulo.CalcularArea());

            Figura rectangulo = new Figura("rectangulo", baseFigura: 5, altura: 10);
            Console.WriteLine("Área del rectángulo: " + rectangulo.CalcularArea());

            Figura triangulo = new Figura("triangulo", baseFigura: 6, altura: 4);
            Console.WriteLine("Área del triángulo: " + triangulo.CalcularArea());
        }
    }
}