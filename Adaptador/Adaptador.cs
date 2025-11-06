using System;

class Adaptador
{
    private string entrada;
    private string salida;

    public Adaptador(string entrada, string salida)
    {
        this.entrada = entrada;
        this.salida = salida;
    }

    public void Convertir()
    {
        Console.WriteLine($"Adaptador convierte de {entrada} a {salida}.");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Adaptador a1 = new Adaptador("Tipo A", "Tipo C");
        a1.Convertir();
        Adaptador a2 = new Adaptador("Tipo B", "Tipo G");
        a2.Convertir();
        Adaptador a3 = new Adaptador("Tipo I", "Tipo A");
        a3.Convertir();
        Adaptador a4 = new Adaptador("Tipo C", "Tipo B");
          a4.Convertir();
        Adaptador a5 = new Adaptador("Tipo G", "Tipo I");
          a5.Convertir();

        
        
    }
}
