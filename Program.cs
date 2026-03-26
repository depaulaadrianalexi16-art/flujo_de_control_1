using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el sueldo mensual: RD$ ");
        double sueldoMensual = Convert.ToDouble(Console.ReadLine());

        // Descuento Seguridad Social (5.91%)
        double descuentoSS = sueldoMensual * 0.0591;
        double sueldoNeto = sueldoMensual - descuentoSS;

        // Anualizar
        double sueldoAnual = sueldoNeto * 12;

        double isrAnual = 0;

        if (sueldoAnual <= 416220)
        {
            isrAnual = 0;
        }
        else if (sueldoAnual <= 624329)
        {
            isrAnual = (sueldoAnual - 416220) * 0.15;
        }
        else if (sueldoAnual <= 867123)
        {
            isrAnual = 31216 + (sueldoAnual - 624329) * 0.20;
        }
        else
        {
            isrAnual = 79776 + (sueldoAnual - 867123) * 0.25;
        }

        double isrMensual = isrAnual / 12;

        Console.WriteLine("\n--- RESULTADO ---");
        Console.WriteLine("Sueldo mensual: RD$ " + sueldoMensual);

        if (isrMensual == 0)
        {
            Console.WriteLine("ISR: N/A (No aplica)");
        }
        else
        {
            Console.WriteLine("ISR mensual: RD$ " + Math.Round(isrMensual, 2));
        }

        Console.ReadKey();
    }
}
