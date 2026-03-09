// 10.	Imprimir un texto varias veces utilizando una función ImprimirRepetido(string texto, int veces).

using System;

class Program
{
    
    static void ImprimirRepetido(string texto, int veces)
    {
        for (int i = 0; i < veces; i++)
        {
            Console.WriteLine(texto);
        }
    }

    static void Main()
    {
        Console.WriteLine("| Ingrese el texto que desea imprimir:");
        string texto = Console.ReadLine();

        Console.WriteLine("| Ingrese la cantidad de veces que desea repetir:");
        int veces = int.Parse(Console.ReadLine());

        while (veces < 1)
        {
            Console.WriteLine("Por favor, ingrese un número entero positivo para las veces:");
        }
        ImprimirRepetido(texto, veces);
    }
}