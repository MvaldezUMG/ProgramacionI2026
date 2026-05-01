namespace Clase6;
public class Caja
{
    private int Largo;
    private int Ancho;
    private int Alto;
    public Caja(int largo, int ancho, int alto)
    {
        Largo = largo;
        Ancho = ancho;
        Alto = alto;
    } //Hacemos publicos los valores que representan la identidad de la clase
    public int getLargo()
    {
        return Largo;
    }
    public int getAncho()
    {
        return Ancho;
    }
    public int getAlto()
    {
        return Alto;
    }

    // public int GetSuperficieFrontal()
    // {
    //     return Alto * Largo;
    // }
    public int SuperficieFrontal
    {
        get
        {
            return Alto + Largo;
        }
    }
}