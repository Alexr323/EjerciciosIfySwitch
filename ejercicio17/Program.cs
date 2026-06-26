using System;
Console.Write("Ingrese la primera longitud: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Ingrese la segunda longitud: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Ingrese la tercera longitud: ");
double c = Convert.ToDouble(Console.ReadLine());
if (a == b && b == c)
{
    Console.WriteLine("Triángulo equilátero.");
}
else if (a == b || a == c || b == c)
{
    Console.WriteLine("Triángulo isósceles.");
}
else
{
    Console.WriteLine("Triángulo escaleno.");
}
