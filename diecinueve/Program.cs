// 19.	Determinar si un número es múltiplo de otro utilizando una función EsMultiplo(int n, int m) que retorne verdadero o falso.

using System;

class Program
{
    static bool EsMultiplo(int n, int m)
    {
        return n % m == 0;   //Compara si uno divide al otro sin dejar residuo, lo que indica que es múltiplo
    }

    static void Main()
    {
        Console.WriteLine("Ingrese el primer número:");
        int numero1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo número:");
        int numero2 = int.Parse(Console.ReadLine());

        bool esMultiplo = EsMultiplo(numero1, numero2);

        if (esMultiplo)
        {
            Console.WriteLine($"El número {numero1} es múltiplo de {numero2}.");
        }
        else
        {
            Console.WriteLine($"El número {numero1} no es múltiplo de {numero2}.");
        }
    }
}   