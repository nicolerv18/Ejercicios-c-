using System;

class Cargador
{
    private string cablePoder;
    private string referencia;
    private string color;

    public Cargador(string cablePoder, string referencia, string color)
    {
        this.cablePoder = cablePoder;
        this.referencia = referencia;
        this.color = color;
    }

    public void Cargar()
    {
        Console.WriteLine($"Cargador {referencia} ({cablePoder}, {color}) está cargando.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Cargador carg1 = new Cargador("USB-C", "X100", "Negro");
        Cargador carg2 = new Cargador("Lightning", "L200", "Blanco");
        Cargador carg3 = new Cargador("Micro-USB", "M300", "Azul");
        Cargador carg4 = new Cargador("USB-A", "A400", "Rojo");
        Cargador carg5 = new Cargador("USB-C", "X500", "Gris");

        carg1.Cargar();
        carg2.Cargar();
        carg3.Cargar();
        carg4.Cargar();
        carg5.Cargar();
    }
}

