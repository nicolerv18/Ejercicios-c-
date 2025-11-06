using System;
namespace cablePoder
{

    class CablePoder
    {
        private string tipo;
        private double longitud;
        private string color;
        private string estado;

        public CablePoder(string tipo, double longitud, string color, string estado)
        {
            this.tipo = tipo;
            this.longitud = longitud;
            this.color = color;
            this.estado = estado;
        }

        public void TransmitirEnergia()
        {
            Console.WriteLine($"Cable de {tipo}, {longitud}m, color {color}, estado {estado} está transmitiendo energía.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            CablePoder cable1 = new CablePoder("Corriente AC", 1.2, "Negro", "Nuevo");
            CablePoder cable2 = new CablePoder("Corriente DC", 0.8, "Negro", "Usado");
            CablePoder cable3 = new CablePoder("Corriente AC", 2.0, "Negro", "Nuevo");
            CablePoder cable4 = new CablePoder("Corriente DC", 1.5, "Negro", "Usado");
            CablePoder cable5 = new CablePoder("Corriente AC", 1.0, "Negro", "Nuevo");

            cable1.TransmitirEnergia();
            cable2.TransmitirEnergia();
            cable3.TransmitirEnergia();
            cable4.TransmitirEnergia();
            cable5.TransmitirEnergia();
        }
    }
}

