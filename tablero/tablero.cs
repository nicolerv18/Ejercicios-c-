using System;

class Tablero
{
    private string color;
    private string material;
    private string tamaño;
    private string tipo;
    private string marca;
    private string forma;
    private double altura;

    public Tablero(string color, string material, string tamaño, string tipo, string marca, string forma, double altura)
    {
        this.color = color;
        this.material = material;
        this.tamaño = tamaño;
        this.tipo = tipo;
        this.marca = marca;
        this.forma = forma;
        this.altura = altura;
    }

    public void MostrarInfo()
    {
        Console.WriteLine($"Tablero {tipo} ({marca}, {color}, {material}, {tamaño}, {forma}, {altura}m de altura)");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Tablero tablero1 = new Tablero("Blanco", "Acrílico", "Grande", "Marcador", "Pilot", "Rectangular", 1.8);
        Tablero tablero2 = new Tablero("Verde", "Madera", "Mediano", "Tiza", "Staedtler", "Cuadrado", 1.5);
        Tablero tablero3 = new Tablero("Negro", "Vidrio", "Pequeño", "Marcador", "Expo", "Ovalado", 1.2);
        Tablero tablero4 = new Tablero("Azul", "Plástico", "Grande", "Tiza", "Faber-Castell", "Rectangular", 1.7);
        Tablero tablero5 = new Tablero("Amarillo", "Metal", "Mediano", "Marcador", "Bic", "Cuadrado", 1.6);

        tablero1.MostrarInfo();
        tablero2.MostrarInfo();
        tablero3.MostrarInfo();
        tablero4.MostrarInfo();
        tablero5.MostrarInfo();
    }
}

