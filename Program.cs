using System;

namespace Proyecto2
{
    class Program
    {
        static void Main(string[] args)
        {
            Calculadora calc = new Calculadora();
            bool continuar = true;

            Console.WriteLine("=== CALCULADORA ===");
            Console.WriteLine("Bienvenido a la calculadora con 4 operaciones básicas\n");

            while (continuar)
            {
                try
                {
                    // Mostrar menú
                    Console.WriteLine("Seleccione una operación:");
                    Console.WriteLine("1. Suma");
                    Console.WriteLine("2. Resta");
                    Console.WriteLine("3. Multiplicación");
                    Console.WriteLine("4. División");
                    Console.WriteLine("5. Salir");
                    Console.Write("Ingrese su opción (1-5): ");

                    string? opcion = Console.ReadLine();

                    if (string.IsNullOrEmpty(opcion))
                    {
                        Console.WriteLine("Por favor ingrese una opción válida.\n");
                        continue;
                    }

                    if (opcion == "5")
                    {
                        continuar = false;
                        Console.WriteLine("¡Gracias por usar la calculadora!");
                        break;
                    }

                    // Solicitar números
                    Console.Write("Ingrese el primer número: ");
                    double num1 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Ingrese el segundo número: ");
                    double num2 = Convert.ToDouble(Console.ReadLine());

                    double resultado = 0;
                    string operacionTexto = "";

                    // Realizar la operación según la opción seleccionada
                    switch (opcion)
                    {
                        case "1":
                            resultado = calc.Suma(num1, num2);
                            operacionTexto = "suma";
                            break;
                        case "2":
                            resultado = calc.Resta(num1, num2);
                            operacionTexto = "resta";
                            break;
                        case "3":
                            resultado = calc.Multiplicacion(num1, num2);
                            operacionTexto = "multiplicación";
                            break;
                        case "4":
                            resultado = calc.Division(num1, num2);
                            operacionTexto = "división";
                            break;
                        default:
                            Console.WriteLine("Opción no válida. Por favor seleccione del 1 al 5.\n");
                            continue;
                    }

                    // Mostrar resultado
                    Console.WriteLine($"\nEl resultado de la {operacionTexto} es: {resultado:F2}");
                    Console.WriteLine("----------------------------------------\n");
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"\nError: {ex.Message}");
                    Console.WriteLine("----------------------------------------\n");
                }
                catch (FormatException)
                {
                    Console.WriteLine("\nError: Por favor ingrese un número válido.");
                    Console.WriteLine("----------------------------------------\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nError inesperado: {ex.Message}");
                    Console.WriteLine("----------------------------------------\n");
                }
            }
        }
    }
}