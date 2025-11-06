using System;

class Locker
{
    private string color;
    private string tamaño;
    private string marca;
    private string modelo;
    private int cantidadCajones;
    private string forma;
    private string estado;

    public Locker(string color, string tamaño, string marca, string modelo, int cantidadCajones, string forma, string estado)
    {
        this.color = color;
        this.tamaño = tamaño;
        this.marca = marca;
        this.modelo = modelo;
        this.cantidadCajones = cantidadCajones;
        this.forma = forma;
        this.estado = estado;
    }

    public void GuardarObjetos()
    {
        Console.WriteLine($"Locker {modelo} ({marca}, {color}, {tamaño}, {forma}, {cantidadCajones} cajones, {estado}) está guardando objetos.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Locker locker1 = new Locker("Gris", "Grande", "MetalBox", "L500", 4, "Rectangular", "Nuevo");
        Locker locker2 = new Locker("Azul", "Mediano", "SafeStore", "S300", 3, "Cuadrado", "Usado");
        Locker locker3 = new Locker("Rojo", "Pequeño", "QuickLock", "Q100", 2, "Cilíndrico", "Nuevo");
        Locker locker4 = new Locker("Negro", "Grande", "SecureIt", "SI700", 5, "Rectangular", "Usado");
        Locker locker5 = new Locker("Blanco", "Mediano", "LockAway", "LA400", 4, "Cuadrado", "Nuevo");

        locker1.GuardarObjetos();
        locker2.GuardarObjetos();
        locker3.GuardarObjetos();
        locker4.GuardarObjetos();
        locker5.GuardarObjetos();
    }
}


