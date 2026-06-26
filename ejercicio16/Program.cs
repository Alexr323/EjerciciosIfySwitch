using System;
Console.Write("Ingrese el precio del producto: ");
double precio = Convert.ToDouble(Console.ReadLine());
double descuento;
double precioFinal;
if (precio < 50)
{
    descuento = 0;
}
else if (precio <= 100)
{
    descuento = precio * 0.05;
}
else
{
    descuento = precio * 0.10;
}
precioFinal = precio - descuento;
Console.WriteLine($"Descuento aplicado: {descuento}");
Console.WriteLine($"Precio final: {precioFinal}");