int[] arreglo = new int [6];

Console.WriteLine("Ingrese valores enteros");
for (int i = 0; i < arreglo.Length; i++)
{
    try
    {
        arreglo[i] = int.Parse(Console.ReadLine());
    }
    catch (Exception error)
    {
        Console.WriteLine(error);
    }
}

int[] arregloInvertido = new int[arreglo.Length];

for (int i = 0; i < arreglo.Length; i++)
{
    arregloInvertido[i] = arreglo[arreglo.Length - 1 - i];
}

Console.WriteLine($"Arreglo Invertido");

for (int i = 0; i < arreglo.Length; i++)
{
    Console.WriteLine(arregloInvertido[i]);
}

Console.WriteLine("");

Console.WriteLine($"Arreglo Original");

for (int i = 0; i < arreglo.Length; i++)
{
    Console.WriteLine(arreglo[i]);
}