// See https://aka.ms/new-console-template for more information

using Clase3;

Console.WriteLine("Hello, World!");

// Pizarron pizarron = new Pizarron(10, 20, "marcador", "blanco");
// pizarron.Escribir("Hola estudiantes");
// string caracteristicas = pizarron.Caracteristicas();
// Console.WriteLine(caracteristicas);
// Pizarron.Imprimir("Hola ");



static void ValoresUnarios()
{
    int valor = 5;
    valor++; //valor = valor + 1
    //valor en este punto tendra el valor 6
    valor--; //equivale a valor = valor -1
    //Otro mecanismo
    valor += 2; 

    bool boleano = false;
    //Operador negacion
    boleano = !boleano;

    var bool1 = false;
    var bool2 = true;
    
    //Operadores logicos
    //and
    var bool3 = bool1 && bool2;
    //or
    var bool4 = bool1 || bool2; 
    
}

static void ManejoDeErrores()
{
 
    try
    {
        Console.WriteLine("Ingrese un numero");
        string numero = Console.ReadLine();
        //Convertimos a tipo double
        double numero1 = double.Parse(numero);
        Console.WriteLine("Ingrese otro numero");
        numero = Console.ReadLine();
        double numero2 = double.Parse(numero);
        double suma = numero1 + numero2;
        Console.WriteLine("La suma es " + suma);
    }
    catch (Exception ex)
    {
        Console.WriteLine("La aplicacion fallo debido a " + ex.Message);
    }
    finally
    {
    
    }
    Console.WriteLine("El programa ha terminado");   
}

static void CalcularPromedio()
{
    Console.WriteLine("Escriba ingresos mes 1");
    double mes1 = double.Parse(Console.ReadLine());
    Console.WriteLine("Escriba ingresos mes 2");
    double mes2 = double.Parse(Console.ReadLine());
    Console.WriteLine("Escriba ingresos mes 3");
    double mes3 = double.Parse(Console.ReadLine());

    double promedio = (mes1 + mes2 + mes3) / 3;
    Console.WriteLine("El promedio es " + promedio);
}

//CalcularPromedio();

static void Temperatura()
{
    Console.WriteLine("Por favor ingresar la temperatura actual");
    string temperatura = Console.ReadLine();
    int numTemperatura = int.Parse(temperatura);
    if (numTemperatura < 20)
    {
        Console.WriteLine("Abrigate bien");
    }
    if (numTemperatura == 20)
    {
        Console.WriteLine("La temperatura es agradable");
    }
    if (numTemperatura > 20)
    {
        Console.WriteLine("Usa ropa ligera");
    }
}
//Temperatura();

static void IfElse()
{
    Console.WriteLine("Ingrese su edad");
    int edad = int.Parse(Console.ReadLine());
    if (edad < 18)
    {
        Console.WriteLine("Usted es menor de edad");
    }
    else
    {
        Console.WriteLine("Usted es mayor de edad");
    }
}
//IfElse();

static void IfAnidadoVersion1()
{
    //Crear un metodo que muestre puede pasar
    //si la edad es mayor a 18 y es de Guatemala
    Console.WriteLine("Ingrese su edad");
    int edad = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese su pais");
    string pais = Console.ReadLine();
    if (edad >= 18)
    {
        if (pais == "Guatemala")
        {
            Console.WriteLine("Puede pasar");
        }
        else
        {
            Console.WriteLine("No puede pasar");
        }
    }
    else
    {
        Console.WriteLine("No puede pasar");
    }
}
//IfAnidadoVersion1();

static void IfAnidadoVersion2()
{
    //Crear un metodo que muestre puede pasar
    //si la edad es mayor a 18 y es de Guatemala
    Console.WriteLine("Ingrese su edad");
    int edad = int.Parse(Console.ReadLine());
    Console.WriteLine("Ingrese su pais");
    string pais = Console.ReadLine();
    if (edad >= 18 && pais == "Guatemala")
    {
        Console.WriteLine("Puede pasar");
    }
    else
    {
        Console.WriteLine("No puede pasar");
    }
}

static void EstructuraSwitch()
{
    Console.WriteLine("Ingrese piedra, papel o tijera en minusculas");
    string seleccion =  Console.ReadLine();
    switch (seleccion)
    {
        case "piedra":
            Console.WriteLine("papel");
            break;
        case "papel":
            Console.WriteLine("tijera");
            break;
        case "tijera":
            Console.WriteLine("piedra");
            break;
        default:
            Console.WriteLine("No conozco esa opcion");
            break;
    }
}

EstructuraSwitch();