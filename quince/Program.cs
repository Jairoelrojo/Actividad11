// 15.	Determinar si un número es par utilizando una función EsPar(int n) que retorne verdadero o falso.

using System;

class Program
{
    static bool EsPar(int n)
    {
        return n % 2 == 0;
    }

    static void Main()
    {
        Console.WriteLine("Ingrese un número:");
        int numero = int.Parse(Console.ReadLine());

        bool esPar = EsPar(numero);

        if (esPar)
        {
            Console.WriteLine($"El número {numero} es par.");
        }
        else
        {
            Console.WriteLine($"El número {numero} es impar.");
        }
    }
}