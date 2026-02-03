int[] dias = new int[10];
int totalTemp = 0;
int contador = 0;

Console.WriteLine("Ingrese las ventas diarias de la semana:");
for (int i = 0; i < 10; i++)
{
    Console.WriteLine($"Dia  {i + 1}");
    try
    {
        dias[i] = int.Parse(Console.ReadLine());
    }
    catch (Exception error)
    {
        Console.WriteLine(error);
    }
}

// temperatura mas alta y mas baja
Console.WriteLine($"La temperatura mas alta es: {dias.Max()}");
Console.WriteLine($"La temperatura mas baja es: {dias.Min()}");

//promedio y validacion de temperaturas
for (int i = 0; i < 10; i++)
{
    totalTemp += dias[i];

    if(dias[i] > 30)
    {
        contador++;
    }

}

Console.WriteLine($"El promedio de temperaturas es: {totalTemp / 10}");

//por encima de 30 grados
Console.WriteLine($"Los dias con temperaturas por encima de 30 grados son: {contador}");
