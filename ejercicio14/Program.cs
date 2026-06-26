using System;
Console.Write("Ingrese la calificación (0-100): ");
int calificacion = Convert.ToInt32(Console.ReadLine());
if (calificacion >= 90 && calificacion <= 100)
{
    Console.WriteLine("A");
}
else if (calificacion >= 80)
{
    Console.WriteLine("B");
}
else if (calificacion >= 70)
{
    Console.WriteLine("C");
}
else if (calificacion >= 60)
{
    Console.WriteLine("D");
}
else if (calificacion >= 0)
{
    Console.WriteLine("F");
}
else
{
    Console.WriteLine("Calificación inválida.");
}