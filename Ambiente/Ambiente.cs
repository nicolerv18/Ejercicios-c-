using System;

class Ambiente
{
    private int numero;
    private int area;

    public Ambiente(int numero, int area)
    {
        this.numero = numero;
        this.area = area;
    }

    public void RealizarClases()
    {
        Console.WriteLine("Clase realizada");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Ambiente amb1 = new Ambiente(209, 3400);
        amb1.RealizarClases();

        Ambiente amb2 = new Ambiente(210, 3400);
        amb2.RealizarClases();

        Ambiente amb3 = new Ambiente(211, 3400);
        amb3.RealizarClases();

        Ambiente amb4 = new Ambiente(212, 3400);
        amb4.RealizarClases();

        Ambiente amb5 = new Ambiente(213, 3400);
        amb5.RealizarClases();
    }
}
