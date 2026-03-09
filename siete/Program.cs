// 7.	Mostrar el doble de un número utilizando una función MostrarDoble(int n).

using System;

class Program
{
    
    static void MostrarDoble(int n)
    {
        int doble = n * 2;
        Console.WriteLine($"El doble de {n} es: {doble}");
    }
static void Main()
    {
        Console.Write("Ingrese un número: ");
        int numero = int.Parse(Console.ReadLine());
        MostrarDoble(numero);
    }
}