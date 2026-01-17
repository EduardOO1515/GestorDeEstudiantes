using System;

namespace GestorDeEstudiantes
{
    class Utilidades
    {
        // Leer texto no vacío
        public static string LeerTexto(string mensaje)
        {
            string texto;
            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(texto));

            return texto;
        }

        // Leer nota válida
        public static double LeerNota(string mensaje)
        {
            double nota;
            string entrada;

            while (true)
            {
                Console.Write(mensaje);
                entrada = Console.ReadLine();

                if (EsNumero(entrada) && double.TryParse(entrada, out nota))
                {
                    if (nota >= 0 && nota <= 100)
                        return nota;
                }

                Console.WriteLine("❌ Nota inválida. Debe ser número entre 0 y 100.");
            }
        }

        // 🔒 Método privado requerido
        private static bool EsNumero(string texto)
        {
            return double.TryParse(texto, out _);
        }

        // 🟣 SOBRECARGA DE MÉTODOS
        public static void MostrarMensaje(string texto)
        {
            Console.WriteLine(texto);
        }

        public static void MostrarMensaje(string texto, int veces)
        {
            for (int i = 0; i < veces; i++)
                Console.WriteLine(texto);
        }
    }
}