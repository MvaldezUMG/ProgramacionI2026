using Clase8;
using Biblioteca;

enum Mes
{
    Enero = 1,
    Febrero,
    Marzo,
    Abril,
    Mayo,
    Junio,
    Julio,
    Agosto,
    Septiembre,
    Octubre,
    Noviembre,
    Diciembre,
}

Auto propio = new Auto("P-404FMX", 105, "Rojo");
Auto rentado = new Auto("P-403CWA", 140, "Verde");

rentado.Reparar();

Audi audiq7 = new Audi("P-343MDS", 200, "Azul", "Q7");

audiq7.Reparar();

Persona persona = new Persona("Juan", "Perez");

//Console.WriteLine(persona.TipoSangre);


Videojuego marioKart;
marioKart.nombre = "Mario Kart";
marioKart.desarrollador = "Nintendo";
marioKart.Detalles();

Cvideojuego mortalKombat = new Cvideojuego("Mortal Kombat", "Konami");
mortalKombat.Detalles();

struct Videojuego
{
    public string nombre;
    public string desarrollador;

    public void Detalles()
    {
        Console.WriteLine(this.nombre + " " + this.desarrollador);
    }
}

class Cvideojuego
{
    public string nombre;
    public string desarrollador;

    public Cvideojuego(string nombre, string desarrollador)
    {
        this.nombre = nombre;
        this.desarrollador = desarrollador;
    }
    public void Detalles()
    {
        Console.WriteLine(this.nombre + " " + this.desarrollador);
    }
}
