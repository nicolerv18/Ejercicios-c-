using System;

class CableVideo
{
    private string tipo;
    private double longitud;
    private string color;
    private string estado;

    public CableVideo(string tipo, double longitud, string color, string estado)
    {
        this.tipo = tipo;
        this.longitud = longitud;
        this.color = color;
        this.estado = estado;
    }

    public void TransmitirDatos()
    {
        Console.WriteLine($"Cable {tipo} ({color}, {longitud}m, {estado}) está transmitiendo datos.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        CableVideo cable1 = new CableVideo("HDMI", 1.5, "Negro", "Nuevo");
        CableVideo cable2 = new CableVideo("VGA", 2.0, "Azul", "Usado");
        CableVideo cable3 = new CableVideo("DVI", 1.0, "Blanco", "Nuevo");
        CableVideo cable4 = new CableVideo("DisplayPort", 1.8, "Gris", "Usado");
        CableVideo cable5 = new CableVideo("RCA", 3.0, "Rojo", "Nuevo");

        cable1.TransmitirDatos();
        cable2.TransmitirDatos();
        cable3.TransmitirDatos();
        cable4.TransmitirDatos();
        cable5.TransmitirDatos();
    }
}

