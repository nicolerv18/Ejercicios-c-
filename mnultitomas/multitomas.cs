using System;

class Multitomas
{
    private string tipo;
    private int cantidadTomas;
    private string color;
    private string tamaño;
    private double longitudCable;
    private string ubicacion;

    public Multitomas(string tipo, int cantidadTomas, string color, string tamaño, double longitudCable, string ubicacion)
    {
        this.tipo = tipo;
        this.cantidadTomas = cantidadTomas;
        this.color = color;
        this.tamaño = tamaño;
        this.longitudCable = longitudCable;
        this.ubicacion = ubicacion;
    }

    public void AumentarFlujoDeEnergia()
    {
        Console.WriteLine($"Multitomas {tipo} ({cantidadTomas} tomas, {color}, {tamaño}, {longitudCable}m cable, ubicada en {ubicacion}) está aumentando el flujo de energía.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Multitomas multitomas1 = new Multitomas("Protegida", 6, "Blanco", "Grande", 2.0, "Oficina");
        Multitomas multitomas2 = new Multitomas("Normal", 4, "Negro", "Mediano", 1.5, "Sala de estar");
        Multitomas multitomas3 = new Multitomas("Con interruptor", 8, "Gris", "Pequeño", 3.0, "Dormitorio");
        Multitomas multitomas4 = new Multitomas("Industrial", 10, "Amarillo", "Grande", 5.0, "Taller");
        Multitomas multitomas5 = new Multitomas("Portátil", 2, "Azul", "Pequeño", 0.5, "Viaje");

        multitomas1.AumentarFlujoDeEnergia();
        multitomas2.AumentarFlujoDeEnergia();
        multitomas3.AumentarFlujoDeEnergia();
        multitomas4.AumentarFlujoDeEnergia();
        multitomas5.AumentarFlujoDeEnergia();
    }
}

