using System;
using System.Collections.Generic;

namespace instancias
{

    public class AireAcondicionado
    {
        public String nombre;
        public String marca;

        public AireAcondicionado(String nombre, String marca)
        {
            this.nombre = nombre;
            this.marca = marca;
        }

        public void enfriar()
        {
            Console.WriteLine("El aire esta enfriando");
        }
    }

    class Program
    {
        static void Main(String[] args)
        {
            AireAcondicionado a2 = new AireAcondicionado("lg", "lol");
            a2.enfriar();
        }
    }
}