using Clase6;

//instanciando la clase
Humano marco = new Humano("Marco");
marco.Presentarse();

Humano juan = new Humano("Juan", "Perez");
juan.Presentarse();

Humano pedro = new Humano("Pedro", "Perez", "azules");

Caja caja = new Caja(10,4,5);
Console.WriteLine(caja.getAlto());
Console.WriteLine(caja.getLargo());
Console.WriteLine(caja.getAncho());
//Como metodo
//Console.WriteLine(caja.SuperficieFrontal());
Console.WriteLine(caja.SuperficieFrontal);