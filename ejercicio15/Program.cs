using System;
Console.Write("Ingrese la primera longitud: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Ingrese la segunda longitud: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Ingrese la tercera longitud: ");
double c = Convert.ToDouble(Console.ReadLine());
if (a + b > c && a + c > b && b + c > a)
{
    Console.WriteLine("Las longitudes SÍ pueden formar un triángulo.");
}
else
{
    Console.WriteLine("Las longitudes NO pueden formar un triángulo.");
}