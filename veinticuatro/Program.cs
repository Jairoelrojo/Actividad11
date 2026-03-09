// 24.	Calcular el factorial de un número utilizando una función Factorial(int n).
//El factorial de un número n es el resultado acumulado de multiplicar todos los números enteros positivos desde 1 hasta n.


using System;

class Program
{

    static long Factorial(int n)
    {
        if (n < 0)
        {
            Console.WriteLine("El número debe ser no negativo.");
            return -1; // valor especial para indicar error
        }

        if (n == 0 || n == 1)
            return 1;

        long resultado = 1;
        for (int i = 2; i <= n; i++)
        {
            resultado *= i;
        }
        return resultado;
    }
    static void Main()
    {
        Console.Write("Ingrese un número para calcular su factorial: ");
        int numero = int.Parse(Console.ReadLine());
        long resultado = Factorial(numero);
        Console.WriteLine($"El factorial de {numero} es: {resultado}");
    }

}