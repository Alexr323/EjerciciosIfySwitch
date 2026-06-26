using System;
Console.Write("Ingrese el primer número: ");
int num1 = Convert.ToInt32(Console.ReadLine());
Console.Write("Ingrese el segundo número: ");
int num2 = Convert.ToInt32(Console.ReadLine());
Console.Write("Ingrese el tercer número: ");
int num3 = Convert.ToInt32(Console.ReadLine());
if (num1 >= num2 && num1 >= num3)
{
    Console.WriteLine("El mayor es el primer número.");
}
else if (num2 >= num1 && num2 >= num3)
{
    Console.WriteLine("El mayor es el segundo número.");
}
else
{
    Console.WriteLine("El mayor es el tercer número.");
}