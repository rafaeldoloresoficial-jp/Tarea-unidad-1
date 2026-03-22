using System;
using System.Collections.Generic;

namespace CalculadoraGenerica
{
    class Program
    {
        static double Calcular(List<double> lista, Operacion operacion)
        {
            if (lista.Count < 2)
                throw new InvalidOperationException("Debe haber al menos dos números.");

            double resultado = lista[0];

            for (int i = 1; i < lista.Count; i++)
            {
                resultado = operacion(resultado, lista[i]);
            }

            return resultado;
        }

        static void Main(string[] args)
        {
            ListaNumeros<double> lista = new ListaNumeros<double>();

            while (true)
            {
                Console.WriteLine("\n--- MENÚ ---");
                Console.WriteLine("1. Agregar número");
                Console.WriteLine("2. Sumar");
                Console.WriteLine("3. Restar");
                Console.WriteLine("4. Multiplicar");
                Console.WriteLine("5. Dividir");
                Console.WriteLine("6. Salir");

                Console.Write("Seleccione una opción: ");

                int opcion = int.Parse(Console.ReadLine());

                try
                {
                    switch (opcion)
                    {
                        case 1:
                            Console.Write("Ingrese un número: ");
                            double numero = double.Parse(Console.ReadLine());
                            lista.AgregarNumero(numero);
                            break;

                        case 2:
                            Console.WriteLine("Resultado: " + Calcular(lista.ObtenerNumeros(), Operaciones.Sumar));
                            break;

                        case 3:
                            Console.WriteLine("Resultado: " + Calcular(lista.ObtenerNumeros(), Operaciones.Restar));
                            break;

                        case 4:
                            Console.WriteLine("Resultado: " + Calcular(lista.ObtenerNumeros(), Operaciones.Multiplicar));
                            break;

                        case 5:
                            Console.WriteLine("Resultado: " + Calcular(lista.ObtenerNumeros(), Operaciones.Dividir));
                            break;

                        case 6:
                            return;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}