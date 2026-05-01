
static void BucleFor()
{
    //i++ es igual a i=i+1
    for (int i = 0; i < 5; i++)
    {
       Console.WriteLine(i + 1);   
    }
    for (int i = 5; i >= 1; i--)
    {
        Console.WriteLine(i);
    }
}

static void BucleWhile()
{
    int i = 1;
    while (i <= 10)
    {
        Console.WriteLine(i);
        i++;
    }
}

static void BucleDoWhile()
{
    string opcion;
    do
    {
        Console.WriteLine("1. Calcular suma");
        Console.WriteLine("2. Calcular multiplicacion");
        Console.WriteLine("3. Calcular division");
        Console.WriteLine("4. Salir");
        Console.WriteLine("Ingrese la opcion:");
        opcion = Console.ReadLine();
    } while (opcion != "4");
}

static void SinDoWhile()
{
    Console.WriteLine("1. Calcular suma");
    Console.WriteLine("2. Calcular multiplicacion");
    Console.WriteLine("3. Calcular division");
    Console.WriteLine("4. Salir");
    Console.WriteLine("Ingrese la opcion:");
    string opcion = Console.ReadLine();
    while (opcion != "4")
    {
        Console.WriteLine("1. Calcular suma");
        Console.WriteLine("2. Calcular multiplicacion");
        Console.WriteLine("3. Calcular division");
        Console.WriteLine("4. Salir");
        Console.WriteLine("Ingrese la opcion:");
        opcion = Console.ReadLine();
    }
}

static void BucleConBreak()
{
    for (int i = 0; i < 10; i++)
    {
        if (i == 5)
        {
            break;
        }
        Console.WriteLine(i);
    }
}

static void BucleConContinue()
{
    for (int i = 0; i < 10; i++)
    {
        if (i % 2 > 0)
        {
            continue;
        }
        Console.WriteLine(i);
    }
}


//BucleFor();
//BucleWhile();
//BucleDoWhile();
//SinDoWhile();
//BucleConBreak();
BucleConContinue();