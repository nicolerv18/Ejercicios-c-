using System;

class Mesa
{
    private string color;
    private int altura;
    private int ancho;

    public Mesa(string color, int altura, int ancho)
    {
        this.color = color;
        this.altura = altura;
        this.ancho = ancho;
    }

    public void BrindarSoporte()
    {
        Console.WriteLine($"Mesa {color} de {altura}cm de altura y {ancho}cm de ancho está brindando soporte.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Mesa mesa1 = new Mesa("Roja", 75, 40);
        Mesa mesa2 = new Mesa("Verde", 75, 40);
        Mesa mesa3 = new Mesa("Gris", 75, 40);
        Mesa mesa4 = new Mesa("Café", 75, 40);
        Mesa mesa5 = new Mesa("Amarilla", 75, 40);

        mesa1.BrindarSoporte();
        mesa2.BrindarSoporte();
        mesa3.BrindarSoporte();
        mesa4.BrindarSoporte();
        mesa5.BrindarSoporte();
    }
}

