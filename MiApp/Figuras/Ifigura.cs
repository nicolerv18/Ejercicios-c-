using System;
using System.Collections.Generic;

namespace MiApp
{
    public interface IFigura
    {
        double CalcularArea();
    }

    public abstract class Figura : IFigura
    {
        public abstract double CalcularArea();
    }

    public class Circulo : Figura
    {
        public double Radio { get; set; }

        public override double CalcularArea()
        {
            return Math.PI * Radio * Radio;
        }
    }

    public class Rectangulo : Figura
    {
        public double Base { get; set; }
        public double Altura { get; set; }

        public override double CalcularArea()
        {
            return Base * Altura;
        }
    }


    public class CalculadorArea
    {
        public double CalcularArea(IFigura figura)
        {
            return figura.CalcularArea();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Circulo c1 = new Circulo { Radio = 3 };
            Rectangulo r1 = new Rectangulo { Base = 2, Altura = 3 };

            CalculadorArea calcular = new CalculadorArea();

            double areaCirculo = calcular.CalcularArea(c1);
            double areaRectangulo = calcular.CalcularArea(r1);

            Console.WriteLine($"Área del círculo: {areaCirculo}");
            Console.WriteLine($"Área del rectángulo: {areaRectangulo}");
        }
    }

}