namespace Clase3;

public class Pizarron
{
    private double altura;
    private double ancho;
    private string tipo;
    private string color;
    //Constructor para crear los objetos.
    public Pizarron(double altura, double ancho, string tipo, string color)
    {
        this.altura = altura;
        this.ancho = ancho;
        this.tipo = tipo;
        this.color = color;
    }
    public void Escribir(string contenido)
    {
        Console.WriteLine(contenido);
    }

    public string Caracteristicas()
    {
        return "Tipo :" + tipo + ", Color:" + color;
    }

    public static void  Imprimir(string mensaje)
    {
        Console.WriteLine("Esto se escribe desde static" +mensaje);
    }
    
}