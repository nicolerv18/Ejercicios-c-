using System;

class Impresora
{
    private string color;
    private string marca;
    private bool scanner;

    public Impresora(string color, string marca, bool scanner)
    {
        this.color = color;
        this.marca = marca;
        this.scanner = scanner;
    }

    public void Imprimir()
    {
        string tieneScanner = scanner ? "con escáner" : "sin escáner";
        Console.WriteLine($"Impresora {marca} ({color}, {tieneScanner}) está imprimiendo.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Impresora impri1 = new Impresora("Negro", "HP", true);
        Impresora impri2 = new Impresora("Blanco", "Canon", false);
        Impresora impri3 = new Impresora("Gris", "Epson", true);
        Impresora impri4 = new Impresora("Rojo", "Brother", false);
        Impresora impri5 = new Impresora("Azul", "Samsung", true);

        impri1.Imprimir();
        impri2.Imprimir();
        impri3.Imprimir();
        impri4.Imprimir();
        impri5.Imprimir();
    }
}

