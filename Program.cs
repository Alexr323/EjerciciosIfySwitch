using System;
class Program
{
    static void Main()
    {
        Console.Write("Ingrese un número: ");
        double numero = Convert.ToDouble(Console.ReadLine());
        if (numero > 0)
        {
            Console.WriteLine("El número es positivo.");
        }
        else if (numero < 0)
        {
            Console.WriteLine("El número es negativo.");
        }
        else
        {
            Console.WriteLine("El número es cero.");
        }
    }
}
