using System;

namespace GestorDeEstudiantes
{
    class Program
    {
        static void Main(string[] args)
        {
            Estudiante estudiante = new Estudiante();
            bool registrado = false;
            int opcion;

            do
            {
                Console.WriteLine("\n==== GESTOR DE ESTUDIANTES ====");
                Console.WriteLine("1) Registrar estudiante");
                Console.WriteLine("2) Mostrar resumen del estudiante");
                Console.WriteLine("3) Calcular promedio");
                Console.WriteLine("4) Salir");
                Console.Write("Seleccione una opción: ");

                // Validación para evitar que el programa se caiga
                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("❌ Entrada inválida. Intente de nuevo.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        estudiante.RegistrarDatos();
                        registrado = true;
                        Console.WriteLine("✅ Estudiante registrado correctamente.");
                        break;

                    case 2:
                        if (registrado)
                            estudiante.MostrarResumen();
                        else
                            Console.WriteLine("⚠️ Primero debe registrar un estudiante.");
                        break;

                    case 3:
                        if (registrado)
                        {
                            double promedio = estudiante.CalcularPromedio();
                            Console.WriteLine("📊 Promedio del estudiante: " + promedio.ToString("F2"));
                        }
                        else
                            Console.WriteLine("⚠️ Primero debe registrar un estudiante.");
                        break;

                    case 4:
                        Console.WriteLine("👋 Saliendo del sistema...");
                        break;

                    default:
                        Console.WriteLine("❌ Opción fuera de rango.");
                        break;
                }

            } while (opcion != 4);
        }
    }
}