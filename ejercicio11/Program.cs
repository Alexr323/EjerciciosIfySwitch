using System;
Console.Write("Ingrese su salario mensual: ");
double salario = Convert.ToDouble(Console.ReadLine());
double impuesto;
double salarioFinal;
if (salario < 10000)
{
    impuesto = 0;
}
else if (salario <= 30000)
{
    impuesto = salario * 0.10;
}
else
{
    impuesto = salario * 0.20;
}
salarioFinal = salario - impuesto;
Console.WriteLine($"Impuesto a pagar: {impuesto}");
Console.WriteLine($"Salario final: {salarioFinal}");