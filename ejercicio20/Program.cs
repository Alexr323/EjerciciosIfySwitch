using System;
using System.Globalization;
class Program
{
    static void Main()
    {
        Console.Write("Ingrese su peso en kg: ");
        double peso = Convert.ToDouble(Console.ReadLine());
        Console.Write("Ingrese su altura en metros: ");
        string input = Console.ReadLine();
        input = input.Replace(",", ".");
        double altura = Convert.ToDouble(input, CultureInfo.InvariantCulture);
        double imc = peso / (altura * altura);
        Console.WriteLine("IMC: " + imc.ToString("F2"));
        if (imc < 18.5)
            Console.WriteLine("Bajo peso");
        else if (imc < 25)
            Console.WriteLine("Normal");
        else if (imc < 30)
            Console.WriteLine("Sobrepeso");
        else
            Console.WriteLine("Obesidad");
    }
}