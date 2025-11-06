using System;

class Aprendiz
{
    private string nombre;
    private string documento;
    private string tipoDocumento;

    public Aprendiz(string nombre, string documento, string tipoDocumento)
    {
        this.nombre = nombre;
        this.documento = documento;
        this.tipoDocumento = tipoDocumento;
    }

    public void Caminar()
    {
        Console.WriteLine($"{nombre} está caminando.");
    }

    public void Hablar()
    {
        Console.WriteLine($"{nombre} está hablando.");
    }

    public void Comer()
    {
        Console.WriteLine($"{nombre} está comiendo.");
    }

    public void MostrarDatos()
    {
        Console.WriteLine($"Nombre: {nombre}, Documento: {documento}, Tipo: {tipoDocumento}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Aprendiz apren1 = new Aprendiz("Nicole", "1031652982", "CC");
        Aprendiz apren2 = new Aprendiz("Maria", "1098765432", "TI");
        Aprendiz apren3 = new Aprendiz("Victoria", "1023456789", "CC");
        Aprendiz apren4 = new Aprendiz("Pilar", "1076543210", "CC");
        Aprendiz apren5 = new Aprendiz("Valentina", "1012345678", "CC");

        apren1.MostrarDatos(); apren1.Caminar(); apren1.Hablar(); apren1.Comer();
        apren2.MostrarDatos(); apren2.Caminar(); apren2.Hablar(); apren2.Comer();
        apren3.MostrarDatos(); apren3.Caminar(); apren3.Hablar(); apren3.Comer();
        apren4.MostrarDatos(); apren4.Caminar(); apren4.Hablar(); apren4.Comer();
        apren5.MostrarDatos(); apren5.Caminar(); apren5.Hablar(); apren5.Comer();
    }
}
