using System;

class Televisor
{
    private string marca;
    private byte pulgada;
    private string color;

    public Televisor(string marca, byte pulgada, string color)
    {
        this.marca = marca;
        this.pulgada = pulgada;
        this.color = color;
    }

    public void ReproducirImagen()
    {
        Console.WriteLine($"Televisor {marca} de {pulgada}\" en color {color} está reproduciendo imagen.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Televisor televisor1 = new Televisor("Lg", 56, "negro");
        Televisor televisor2 = new Televisor("Samsung", 65, "negro");
        Televisor televisor3 = new Televisor("Kaley", 55, "negro");
        Televisor televisor4 = new Televisor("Lg", 30, "negro");
        Televisor televisor5 = new Televisor("Lg", 40, "negro");

        televisor1.ReproducirImagen();
        televisor2.ReproducirImagen();
        televisor3.ReproducirImagen();
        televisor4.ReproducirImagen();
        televisor5.ReproducirImagen();
    }
}

