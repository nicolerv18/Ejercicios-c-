using System;

class Soporte
{
    private string tipo;
    private string material;
    private string color;
    private string tamaño;
    private string marca;
    private string modelo;
    private string estado;

    public Soporte(string tipo, string material, string color, string tamaño, string marca, string modelo, string estado)
    {
        this.tipo = tipo;
        this.material = material;
        this.color = color;
        this.tamaño = tamaño;
        this.marca = marca;
        this.modelo = modelo;
        this.estado = estado;
    }

    public void MostrarInfo()
    {
        Console.WriteLine($"Soporte {tipo} ({marca} {modelo}, {material}, {color}, {tamaño}, {estado}) listo para uso.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Soporte soporte1 = new Soporte("TV", "Metal", "Negro", "Mediano", "LG", "MountPro", "Nuevo");
        Soporte soporte2 = new Soporte("Monitor", "Plástico", "Blanco", "Pequeño", "Samsung", "StandX", "Usado");
        Soporte soporte3 = new Soporte("Proyector", "Aluminio", "Gris", "Grande", "Epson", "ProjMax", "Nuevo");
        Soporte soporte4 = new Soporte("Altavoz", "Madera", "Marrón", "Mediano", "Bose", "SoundStand", "Usado");
        Soporte soporte5 = new Soporte("Cámara", "Plástico", "Negro", "Pequeño", "Canon", "CamMount", "Nuevo");

        soporte1.MostrarInfo();
        soporte2.MostrarInfo();
        soporte3.MostrarInfo();
        soporte4.MostrarInfo();
        soporte5.MostrarInfo();
    }
}

