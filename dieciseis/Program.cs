// 16.	Determinar si un número es positivo utilizando una función EsPositivo(int n) que retorne verdadero o falso.

using System;

class Program
{
    static bool EsPositivo(int n)
    {
        return n > 0;
    }

    static void Main()
    {
        Console.WriteLine("Ingrese un número:");
        int numero = int.Parse(Console.ReadLine());

        bool esPositivo = EsPositivo(numero);

        if (esPositivo)
        {
            Console.WriteLine($"El número {numero} es positivo.");
        }
        else
        {
            Console.WriteLine($"El número {numero} no es positivo.");
        }
    }
}