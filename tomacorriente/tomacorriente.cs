using System;

class TomaCorriente
{
    private string ubicacion;
    private bool tieneEnergia;

    public TomaCorriente(string ubicacion, bool tieneEnergia)
    {
        this.ubicacion = ubicacion;
        this.tieneEnergia = tieneEnergia;
    }

    public void Verificar()
    {
        if (tieneEnergia)
        {
            Console.WriteLine($"Toma en {ubicacion} tiene energía disponible.");
        }
        else
        {
            Console.WriteLine($"Toma en {ubicacion} está sin energía.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        TomaCorriente t1 = new TomaCorriente("Sala", true);
        TomaCorriente t2 = new TomaCorriente("Cocina", false);
        TomaCorriente t3 = new TomaCorriente("Oficina", true);
        TomaCorriente t4 = new TomaCorriente("Habitación", true);
        TomaCorriente t5 = new TomaCorriente("Patio", false);

        t1.Verificar();
        t2.Verificar();
        t3.Verificar();
        t4.Verificar();
        t5.Verificar();
    }
}

