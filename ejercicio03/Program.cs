using System;
Console.Write("Ingrese su edad: ");
int edad = Convert.ToInt32(Console.ReadLine());
if (edad >= 18)
{
    Console.WriteLine("Es mayor de edad.");
}
else
{
    Console.WriteLine("Es menor de edad.");
}