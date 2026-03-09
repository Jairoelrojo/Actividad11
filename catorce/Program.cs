// 14.	Dividir dos números utilizando una función Dividir(double a, double b) que retorne el resultado.

using System;

class Program
{
    static double Dividir(double a, double b)
    {
        if (b == 0)
        {
            Console.WriteLine("¡¡ Error: División por cero no permitida.!!");
            return 0;
        }
        return a / b;
    }

    static void Main()
    {
        Console.WriteLine("Ingrese el primer número:");
        double numero1 = double.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo número:");
        double numero2 = double.Parse(Console.ReadLine());

        double resultado = Dividir(numero1, numero2);
        Console.WriteLine($"El resultado de dividir {numero1} entre {numero2} es: {resultado}");
    }
}