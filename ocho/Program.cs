// 8.	Mostrar el cuadrado de un número utilizando una función MostrarCuadrado(int n).

using System;

class Program
{
  
    static void MostrarCuadrado(int n)
    {
        int cuadrado = n * n;
        Console.WriteLine($"El cuadrado de {n} es: {cuadrado}");
    }
  static void Main()
    {
        Console.Write("Ingrese un número: ");
        int numero = int.Parse(Console.ReadLine());

        MostrarCuadrado(numero);
    }
}