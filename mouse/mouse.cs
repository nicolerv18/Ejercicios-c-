using System;

class Mouse
{
    private string tipo;
    private string marca;
    private string modelo;
    private string color;
    private int DPI;
    private string forma;
    private string tamaño;
    private string estado;

    public Mouse(string tipo, string marca, string modelo, string color, int DPI, string forma, string tamaño, string estado)
    {
        this.tipo = tipo;
        this.marca = marca;
        this.modelo = modelo;
        this.color = color;
        this.DPI = DPI;
        this.forma = forma;
        this.tamaño = tamaño;
        this.estado = estado;
    }

    public void MoverCursor()
    {
        Console.WriteLine($"Mouse {modelo} ({marca}, {tipo}, {color}, {DPI} DPI) está moviendo el cursor.");
    }

    public void Clickear()
    {
        Console.WriteLine($"Mouse {modelo} está haciendo clic.");
    }

    public void DesplazarPestaña()
    {
        Console.WriteLine($"Mouse {modelo} está desplazando pestañas.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Mouse mouse1 = new Mouse("Inalámbrico", "Logitech", "MX Master 3", "Gris", 16000, "Ergonómica", "Mediano", "Nuevo");
        Mouse mouse2 = new Mouse("Alámbrico", "Razer", "DeathAdder V2", "Negro", 20000, "Ergonómica", "Grande", "Usado");
        Mouse mouse3 = new Mouse("Inalámbrico", "Microsoft", "Surface Mouse", "Plateado", 4000, "Estándar", "Pequeño", "Nuevo");
        Mouse mouse4 = new Mouse("Alámbrico", "Corsair", "Harpoon RGB", "Blanco", 10000, "Estándar", "Mediano", "Usado");
        Mouse mouse5 = new Mouse("Inalámbrico", "Apple", "Magic Mouse 2", "Blanco", 1300, "Estándar", "Pequeño", "Nuevo");

        mouse1.MoverCursor(); mouse1.Clickear(); mouse1.DesplazarPestaña();
        mouse2.MoverCursor(); mouse2.Clickear(); mouse2.DesplazarPestaña();
        mouse3.MoverCursor(); mouse3.Clickear(); mouse3.DesplazarPestaña();
        mouse4.MoverCursor(); mouse4.Clickear(); mouse4.DesplazarPestaña();
        mouse5.MoverCursor(); mouse5.Clickear(); mouse5.DesplazarPestaña();
    }
}

