//Declaracion de arreglos

using Clase7;

int[] arreglo = new int[10];
//Declaramos con los valores que posee.
int[] arreglo2 = new int[]{1,2,4,5};
//Tercera forma de declaracion
int[] arreglo3 = [1,5,7,6];
//Cuarta forma
int[] arreglo4 = {4,6,8,9};

arreglo[0] = 10;
arreglo[1] = 12;
arreglo[2] = 3;

Console.WriteLine(arreglo[0]);
//ERROR: El numero es mayor al limite
//Console.WriteLine(arreglo[10]);
for (int i = 0; i < arreglo.Length; i++)
{
    Console.WriteLine("posicion {0} valor {1}", i, arreglo[i]);
}
//Se usa si no necesitamos el numero indice.
foreach (int valor in arreglo)
{
    Console.WriteLine(valor);
}

ArregloMultidimensional();

static void ArregloMultidimensional()
{
    string[,] matriz2D = new string[,]
    {
        {"A", "B", "C"},
        {"D", "E", "F"},
        {"G", "H", "I"},
    };
    string[,,] matriz3D = new string[,,]
    {
        {
            {"A", "B", "C"},
            {"D", "E", "F"},
        },
        {
            {"A", "B", "C"},
            {"D", "E", "F"},
        }
    };
    //Recuperar valores
    Console.WriteLine(matriz2D[2,1]);
    //Modificar valores
    matriz2D[2, 2] = "X";
    for (int i = 0; i < matriz2D.GetLength(0); i++)
    {
        for (int j = 0; j < matriz2D.GetLength(1); j++)
        {
            Console.WriteLine(matriz2D[i, j]);
        }
    }
}

PublicacionConImagen pubConImagen = new PublicacionConImagen(1, "Hola",true, "Marco");
pubConImagen.Editar("Hola", false);