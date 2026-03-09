// 11.	Sumar dos números utilizando una función Sumar(int a, int b) que retorne el resultado.

using System;

class Program
{
    
    static int Sumar(int a, int b)
    {
        return a + b;
    }
static void Main()
    {
        Console.WriteLine("Ingrese el primer número:");
        int numero1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo número:");
        int numero2 = int.Parse(Console.ReadLine());

        int resultado = Sumar(numero1, numero2);
        Console.WriteLine($"El resultado de la suma es: {resultado}");
    }

}
