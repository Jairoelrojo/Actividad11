// 17.	Determinar el mayor de dos números utilizando una función Mayor(int a, int b) que retorne el valor mayor.

using System;

class Program
{
    static int Mayor(int a, int b)
    {
        if (a > b)
        {
            return a;
        }
        else
        {
            return b;
        }
    }

    static void Main()
    {
        Console.WriteLine("Ingrese el primer número:");
        int numero1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo número:");
        int numero2 = int.Parse(Console.ReadLine());

        int mayor = Mayor(numero1, numero2);
        Console.WriteLine($"El número mayor entre {numero1} y {numero2} es: {mayor}");
    }
}