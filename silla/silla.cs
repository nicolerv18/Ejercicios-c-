using System;

class Silla
{
    private string color;
    private string material;
    private string modelo;

    public Silla(string color, string material, string modelo)
    {
        this.color = color;
        this.material = material;
        this.modelo = modelo;
    }

    public string Desplazamiento()
    {
        return $"La silla {modelo} de color {color} y material {material} se movió.";
    }
}

class Program
{
    static void Main(string[] args)
    {
        Silla silla1 = new Silla("azul", "plástico", "M2000");
        Silla silla2 = new Silla("verde", "plástico", "R2000");
        Silla silla3 = new Silla("morada", "metal", "M2000");
        Silla silla4 = new Silla("amarilla", "plástico", "M2000");
        Silla silla5 = new Silla("rosada", "madera", "M2000");

        Console.WriteLine(silla1.Desplazamiento());
        Console.WriteLine(silla2.Desplazamiento());
        Console.WriteLine(silla3.Desplazamiento());
        Console.WriteLine(silla4.Desplazamiento());
        Console.WriteLine(silla5.Desplazamiento());
    }
}

