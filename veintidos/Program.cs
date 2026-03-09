// 22.	Repetir un texto varias veces utilizando una función Repetir(string texto, int veces) que retorne el texto repetido.

using System;

class Program
{
    static string Repetir(string texto, int veces)
    {
        string resultado = "";
        for (int i = 0; i < veces; i++)
        {
            resultado += texto + "\n";
        }
        return resultado;
    }

    static void Main()
    {
        Console.WriteLine("Ingrese un texto:");
        string texto = Console.ReadLine();

        Console.WriteLine("Ingrese la cantidad de veces que desea repetir el texto:");
        int veces = int.Parse(Console.ReadLine());

        string textoRepetido = Repetir(texto, veces);

        Console.WriteLine($"El texto repetido es: {textoRepetido}");
    }
}