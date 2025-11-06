using System;
namespace ejemplo
{
    public abstract class Figura
    {
        public abstract double CalcularArea();
    }

    public class Circulo : Figura
    {
        public double Radio;

        public Circulo(double radio)
        {
            Radio = radio;
        }

        public override double CalcularArea()
        {
            return Math.PI * Radio * Radio;
        }
    }

    public class Rectangulo : Figura
    {
        private double Altura;
        private double Base;

        public Rectangulo(double Altura, double Base)
        {
            this.Altura = Altura;
            this.Base = Base;
        }

        public override double CalcularArea()
        {
            return Altura * Base;
        }

    }

    public class Triangulo : Figura
    {
        private double Base;
        private double Altura;

        public Triangulo(double Base, double Altura)
        {
            this.Base = Base;
            this.Altura = Altura;
        }

        public override double CalcularArea()
        {
            double Area = (Base * Altura) / 2;
            Console.Write("El Area del Triangulo es: " + Area);
            return Area;
        }
    }

 public class Program
    {
    static void Main2(string[] args)
        {
            Circulo c1 = new Circulo( 2);
             Console.WriteLine("Area del Circulo"+ c1.CalcularArea());
            Rectangulo r1 = new Rectangulo( 12, 24);
            Console.WriteLine("Area del rectangulo: "+r1.CalcularArea());
            
        }
    
 }
}
