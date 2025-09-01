using System;
using System.Collections.Generic;
using VictorVS;

namespace VictorVS
{
    class Program
    {
        // Mapa número ‒> acción
        static readonly Dictionary<int, Action> _ejercicios = new()
        {
            { 1, Busqueda.Run },
            { 2, Inversion.Run },
            { 3, Nummayoromenor.Run },
            { 4, Promedades.Run },
            { 5, Registrocalif.Run },
        };

        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("**********************************************************");
            Console.WriteLine(" ¡Hola! ¡Estos son mis ejercicios de C# :)!");
            Console.WriteLine("**********************************************************");
            Console.Clear();
            Console.WriteLine("1. Búsqueda de un nombre en un arreglo.");
            Console.WriteLine("2. Inversión de nombres en un arreglo.");
            Console.WriteLine("3. Número mayor y menor en un arreglo.");
            Console.WriteLine("4. Promedio de edades en un arreglo.");
            Console.WriteLine("5. Registro de calificaciones en un arreglo.");
            Console.WriteLine(" Digite un número del 1 al 5 para ejecutar el ejercicio correspondiente.");

            if (int.TryParse(Console.ReadLine(), out int n) && _ejercicios.TryGetValue(n, out var accion))
            {
                Console.Clear();
                accion.Invoke();          // Lanza el ejercicio elegido
            }
            else
            {
                Console.WriteLine("Número no válido.");
            }
            Console.WriteLine("Presione '1' para escoger otro ejercicio o cualquier otra tecla para salir.");
            if (Console.ReadKey().Key == ConsoleKey.D1)
            {
                System.Threading.Thread.Sleep(2000); // Espera un segundo para que el usuario vea el mensaje
                Main(args); // Reinicia el programa para permitir la selección de otro ejercicio
            }
            else
            {
                Console.WriteLine("\n¡Gracias por usar el programa! ¡Hasta luego!");
            }
        }
    }
}