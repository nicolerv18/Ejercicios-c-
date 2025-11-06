using System;

class Lampara
{
    private byte cantBombillos;
    private int voltios;
    private string referencia;

    public Lampara(byte cantBombillos, int voltios, string referencia)
    {
        this.cantBombillos = cantBombillos;
        this.voltios = voltios;
        this.referencia = referencia;
    }

    public void Encender()
    {
        Console.WriteLine($"Lámpara {referencia} encendida con {cantBombillos} bombillos a {voltios}V.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Lampara l1 = new Lampara(1, 110, "L100");
        Lampara l2 = new Lampara(2, 220, "L200");
        Lampara l3 = new Lampara(3, 110, "L300");
        Lampara l4 = new Lampara(4, 220, "L400");
        Lampara l5 = new Lampara(5, 110, "L500");

        l1.Encender();
        l2.Encender();
        l3.Encender();
        l4.Encender();
        l5.Encender();
    }
}
