// 21.	Contar la cantidad de vocales dentro de un texto utilizando una función ContarVocales(string texto).

using System;

class Program
{
    static int ContarVocales(string texto)
    {
        int contador = 0;
        texto = texto.ToLower(); // Convertimos todo a minúsculas

        foreach (char letra in texto)
        {
            if (letra == 'a' || letra == 'e' || letra == 'i' || letra == 'o' || letra == 'u')
            {
                contador++;
            }
        }

        return contador;
    }

    static void Main()
    {
        Console.WriteLine("Ingrese un texto:");
        string texto = Console.ReadLine();

        int cantidadVocales = ContarVocales(texto);

        Console.WriteLine($"La cantidad de vocales en el texto es: {cantidadVocales}");
    }
}