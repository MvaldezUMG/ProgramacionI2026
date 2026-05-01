namespace Biblioteca;

public class Alumno : Persona
{
    Alumno(string nombre, string edad) : base(nombre, edad)
    { }

    public void ProbarPrivado()
    {
        Console.WriteLine(this.TipoSangre);
    }
}