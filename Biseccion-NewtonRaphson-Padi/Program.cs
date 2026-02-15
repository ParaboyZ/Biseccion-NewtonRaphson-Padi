using System;

class Program
{
    // Función Bisección
    static double f1(double x) => 5 * Math.Pow(x, 3) - 5 * Math.Pow(x, 2) + 6 * x - 2;

    // Función Newton-Raphson
    static double f2(double x) => Math.Pow(x, 5) - 3 * Math.Pow(x, 2) - 4 * x + 9;
    static double df2(double x) => 5 * Math.Pow(x, 4) - 6 * x - 4;

    static void Main()
    {
        Console.WriteLine("--- MÉTODO DE BISECCIÓN ---");
        double a = 0, b = 1, xr = 0;
        for (int i = 0; i < 20; i++)
        {
            xr = (a + b) / 2;
            if (f1(a) * f1(xr) < 0) b = xr;
            else a = xr;
        }
        Console.WriteLine($"Raíz aproximada: {xr:F4}");

        Console.WriteLine("\n--- MÉTODO DE NEWTON-RAPHSON ---");
        double x0 = -2;
        for (int i = 0; i < 10; i++)
        {
            x0 = x0 - (f2(x0) / df2(x0));
        }
        Console.WriteLine($"Raíz aproximada: {x0:F4}");
    }
}