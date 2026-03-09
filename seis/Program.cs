// 6.	Saludar a una persona utilizando una función Saludar(string nombre) que imprima “Hola + nombre”.

using System;

class Program
{
    static void Saludar(string nombre)
    {
        Console.WriteLine($"Hola {nombre}");
    }
    static void Main()
    {
        Console.WriteLine("Ingrese su nombre:");
        string nombre = Console.ReadLine();

        Saludar(nombre);
    }
}