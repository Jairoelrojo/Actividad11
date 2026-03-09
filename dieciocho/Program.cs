// 18.	Determinar el menor de tres números utilizando una función MenorDeTres(int a, int b, int c) que retorne el valor menor.

using System;

class Program
{
    static int MenorDeTres(int a, int b, int c)
    {
        if (a < b && a < c)
        {
            return a;
        }
        else if (b < a && b < c)
        {
            return b;
        }
        else
        {
            return c;
        }
    }

    static void Main()
    {
        Console.WriteLine("Ingrese el primer número:");
        int numero1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo número:");
        int numero2 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el tercer número:");
        int numero3 = int.Parse(Console.ReadLine());

        int menor = MenorDeTres(numero1, numero2, numero3);

        Console.WriteLine($"El número menor entre {numero1}, {numero2} y {numero3} es: {menor}");
    }
}