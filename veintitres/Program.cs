// 23.	Calcular la suma de los números del 1 hasta N utilizando una función SumarDel1AlN(int n).

using System;

class Program
{
    static int SumarDel1AlN(int n)
    {
        int suma = 0;
        for (int i = 1; i <= n; i++)
        {
            suma += i;
        }
        return suma;
    }

    static void Main()
    {
        Console.WriteLine("Ingrese un número:");
        int n = int.Parse(Console.ReadLine());

        int suma = SumarDel1AlN(n);

        Console.WriteLine($"La suma de los números del 1 al {n} es: {suma}");
    }
}