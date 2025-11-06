using System;

class Enchufe
{
    private string tipo;
    private int voltaje;

    public Enchufe(string tipo, int voltaje)
    {
        this.tipo = tipo;
        this.voltaje = voltaje;
    }

    public void Conectar()
    {
        Console.WriteLine($"Enchufe tipo {tipo} conectado a {voltaje}V.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Enchufe e1 = new Enchufe("Tipo A", 110);
        Enchufe e2 = new Enchufe("Tipo C", 220);
        Enchufe e3 = new Enchufe("Tipo G", 230);
        Enchufe e4 = new Enchufe("Tipo I", 240);
        Enchufe e5 = new Enchufe("Tipo B", 110);

        e1.Conectar();
        e2.Conectar();
        e3.Conectar();
        e4.Conectar();
        e5.Conectar();
    }
}

