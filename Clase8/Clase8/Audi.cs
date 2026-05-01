namespace Clase8;

public class Audi : Auto
{
  public string Modelo { get; set; }

  public Audi(string placa, int hp, string color, string modelo) : base(placa, hp, color)
  {
    Modelo = modelo;
  }
  public override void Reparar()
  {
    Console.WriteLine($"Reparando mi AUDI {Modelo}");
  } 
}