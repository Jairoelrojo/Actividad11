// 25.	Determinar si un número es primo utilizando una función EsPrimo(int n) que retorne verdadero o falso.

using System;

class Program
{
    static bool EsPrimo(int n)
    {
        if (n <= 1)
            return false;

        for (int i = 2; i < n; i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }

    static void Main()
    {
        Console.Write("Ingrese un número para verificar si es primo: ");
        int numero = int.Parse(Console.ReadLine());

        bool esPrimo = EsPrimo(numero);

        if (esPrimo)
        {
            Console.WriteLine($"El número {numero} es primo");
        }
        else
        {
            Console.WriteLine($"El número {numero} no es primo");
        }
    }
}