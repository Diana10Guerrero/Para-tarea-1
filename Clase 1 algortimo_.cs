using System;

class Program
{
    static void Main(string[] args)
    {
        // TAREA 1
        double monto = 50000;
        double tasaAnual = 12;
        int meses = 12;

        double tasaMensual = tasaAnual / 100 / 12;
        double cuota = (monto * tasaMensual) / (1 - Math.Pow(1 + tasaMensual, -meses));

        Console.WriteLine("TAREA 1");
        Console.WriteLine($"Monto del préstamo: RD${monto:N2}");
        Console.WriteLine($"Tasa anual: {tasaAnual}%");
        Console.WriteLine($"Tiempo: {meses} meses");
        Console.WriteLine($"Cuota mensual: RD${cuota:N2}");
        Console.WriteLine();


        // TAREA 2
        double sueldoMensual = 30000;
        double sueldoAnual = sueldoMensual * 12;
        double isrAnual = 0;

        Console.WriteLine("TAREA 2");
        Console.WriteLine($"Sueldo: RD${sueldoMensual:N2}");

        if (sueldoAnual <= 416220)
        {
            Console.WriteLine("ISR: N/A");
        }
        else if (sueldoAnual <= 624329)
        {
            isrAnual = (sueldoAnual - 416220) * 0.15;
            Console.WriteLine($"ISR mensual: RD${(isrAnual / 12):N2}");
        }
        else if (sueldoAnual <= 867123)
        {
            isrAnual = 31216 + (sueldoAnual - 624329) * 0.20;
            Console.WriteLine($"ISR mensual: RD${(isrAnual / 12):N2}");
        }
        else
        {
            isrAnual = 79776 + (sueldoAnual - 867123) * 0.25;
            Console.WriteLine($"ISR mensual: RD${(isrAnual / 12):N2}");
        }

        Console.WriteLine();
        Console.WriteLine("Presione una tecla para salir...");
        Console.ReadKey();

    }
}