using System;
Console.Write("Ingrese el primer número: ");
int num1 = Convert.ToInt32(Console.ReadLine());
Console.Write("Ingrese el segundo número: ");
int num2 = Convert.ToInt32(Console.ReadLine());
Console.Write("Ingrese el tercer número: ");
int num3 = Convert.ToInt32(Console.ReadLine());
if (num1 == 0 || num2 == 0 || num3 == 0)
{
    Console.WriteLine("Hay al menos un cero.");
}
else if (num1 > 0 && num2 > 0 && num3 > 0)
{
    Console.WriteLine("Todos son positivos.");
}
else if (num1 < 0 && num2 < 0 && num3 < 0)
{
    Console.WriteLine("Todos son negativos.");
}
else
{
    Console.WriteLine("Son mixtos (positivos y negativos).");
}