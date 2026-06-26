using System;
Console.Write("Ingrese el primer número: ");
int num1 = Convert.ToInt32(Console.ReadLine());
Console.Write("Ingrese el segundo número: ");
int num2 = Convert.ToInt32(Console.ReadLine());
if (num1 > num2)
{
    Console.WriteLine("El primer número es mayor.");
}
else if (num2 > num1)
{
    Console.WriteLine("El segundo número es mayor.");
}
else
{
    Console.WriteLine("Los números son iguales.");
}