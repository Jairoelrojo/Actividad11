// 20.	Contar la cantidad de caracteres de un texto utilizando una función ContarLetras(string texto).
// Length es una propiedad de la clase string que devuelve el número de caracteres en la cadena, incluyendo espacios y caracteres especiales.

using System;

class Program
{
    static int ContarLetras(string texto)
    {
        return texto.Length;  // Devuelve la cantidad de caracteres en el texto, Length incluye espacios y caracteres especiales
    }

    static void Main()
    {
        Console.WriteLine("Ingrese un texto:");
        string texto = Console.ReadLine();

        int cantidadLetras = ContarLetras(texto);

        Console.WriteLine($"La cantidad de caracteres en el texto es: {cantidadLetras}");
    }
}