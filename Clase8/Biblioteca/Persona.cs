namespace Biblioteca;

public class Persona
{
    protected string TipoSangre { get; set; }
    public string Nombre { get; set; }
    public string Edad { get; set; }

    public Persona(string nombre, string edad)
    {
        Nombre = nombre;
        Edad = edad;
    }
}