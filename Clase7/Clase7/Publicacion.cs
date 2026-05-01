namespace Clase7;
public class Publicacion
{
    private static int PublicacionID;
    private int ID;
    private string Titulo;
    private string Autor;
    private bool EsPublico;
    public Publicacion(int id, string titulo, bool esPublico, string Autor)
    {
        this.ID = id;
        this.Titulo = titulo;
        this.Autor = Autor;
        this.EsPublico = esPublico;
    }
    public void Editar(string titulo, bool esPublico)
    {
        this.Titulo = titulo;
        this.EsPublico = esPublico;
    }
}