// Mostrar un menú simple utilizando una función MostrarMenu() con tres opciones.

using System;

class Program
{
    
    static void MostrarMenu()
    {
        Console.WriteLine("| M E N Ú |");
        Console.WriteLine("1. Opción 1");
        Console.WriteLine("2. Opción 2");
        Console.WriteLine("3. Opción 3");
        Console.WriteLine("< Seleccione una opción >");
        string opcion = Console.ReadLine();
        
        switch (opcion)
        {
            case "1":
                Console.WriteLine("Has seleccionado la Opción 1.");
                break;
            case "2":
                Console.WriteLine("Has seleccionado la Opción 2.");
                break;
            case "3":
                Console.WriteLine("Has seleccionado la Opción 3.");
                break;
            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }

    static void Main()
    {
        MostrarMenu();
    }
}