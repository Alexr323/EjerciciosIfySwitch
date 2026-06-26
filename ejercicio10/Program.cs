using System;
Console.Write("Ingrese el valor del ángulo en grados: ");
int angulo = Convert.ToInt32(Console.ReadLine());
if (angulo < 90)
{
    Console.WriteLine("Ángulo agudo.");
}
else if (angulo == 90)
{
    Console.WriteLine("Ángulo recto.");
}
else if (angulo > 90 && angulo < 180)
{
    Console.WriteLine("Ángulo obtuso.");
}
else if (angulo == 180)
{
    Console.WriteLine("Ángulo llano.");
}
else
{
    Console.WriteLine("Ángulo fuera del rango básico.");
}