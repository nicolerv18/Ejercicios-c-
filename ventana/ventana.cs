using System;

class Ventana
{
    private string marca;
    private byte pulgada;
    private string color;

    public Ventana(string marca, byte pulgada, string color)
    {
        this.marca = marca;
        this.pulgada = pulgada;
        this.color = color;
    }

    public void ReproducirImagen()
    {
        Console.WriteLine($"Ventana {marca} de {pulgada}\" en color {color} está reproduciendo imagen.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Ventana ventana1 = new Ventana("Lg", 56, "negro");
        Ventana ventana2 = new Ventana("Samsung", 65, "negro");
        Ventana ventana3 = new Ventana("Kaley", 55, "negro");
        Ventana ventana4 = new Ventana("Lg", 30, "negro");
        Ventana ventana5 = new Ventana("Lg", 40, "negro");

        ventana1.ReproducirImagen();
        ventana2.ReproducirImagen();
        ventana3.ReproducirImagen();
        ventana4.ReproducirImagen();
        ventana5.ReproducirImagen();
    }
}

