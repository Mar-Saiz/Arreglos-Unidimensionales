int[] dias = new int[7];
int totalVendido = 0;
 
Console.WriteLine("Ingrese las ventas diarias de la semana:");
for(int i = 0; i < 7; i ++)
{
    Console.WriteLine($"Dia  {i+1}");
    try 
    { dias[i] = int.Parse(Console.ReadLine()); 
    } 
    catch (Exception error) 
    {
        Console.WriteLine(error);
    }
    
}

// total vendido

for (int i = 0; i < 7; i++) 
{
    totalVendido += dias[i];

}
Console.WriteLine($"El total vendido esta semana es: {totalVendido}");

// promedio vendido

 Console.WriteLine($"El promedio diario es {totalVendido/7}");

// el dia con mayores ventas
Console.WriteLine($"El dia con mayores ventas fue:{dias.Max()} ");
