using System;
Console.Write("Ingrese su edad: ");
int edad = Convert.ToInt32(Console.ReadLine());
if (edad >= 60)
{
    Console.WriteLine("Aplica al descuento del 50%.");
}
else
{
    Console.WriteLine("No aplica al descuento.");
}