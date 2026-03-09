// 9.	Sumar dos números utilizando una función SumarMostrar(int a, int b) y mostrar el resultado.

    ﻿using System;

    class Program
    {
       
        static void SumarMostrar(int a, int b)
        {
            int resultado = a + b;
            Console.WriteLine($"La suma de {a} y {b} es: {resultado}");
        }
 static void Main()
        {
            int numero1 = 5;
            int numero2 = 10;

            SumarMostrar(numero1, numero2);
        }
    }