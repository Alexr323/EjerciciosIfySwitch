using System;
Console.Write("Ingrese la calificación (0-100): ");
int calificacion = Convert.ToInt32(Console.ReadLine());

if (calificacion >= 60)
{
    Console.WriteLine("Aprobado.");
}
else
{
    Console.WriteLine("Reprobado.");
}