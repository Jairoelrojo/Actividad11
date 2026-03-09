// 13.	Multiplicar dos números utilizando una función Multiplicar(int a, int b) que retorne el resultado.

   ﻿using System;

class Program
{
    static int Multiplicar(int a, int b)
    {
        return a * b;
    }

    static void Main()
    {
        Console.WriteLine("Ingrese el primer número:");
        int numero1 = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo número:");
        int numero2 = int.Parse(Console.ReadLine());

        int resultado = Multiplicar(numero1, numero2);
        Console.WriteLine($"El resultado de multiplicar {numero1} y {numero2} es: {resultado}");
    }
}