using System;

namespace GestorDeEstudiantes
{
    class Estudiante
    {
        // 🔒 Atributos privados
        private string nombre;
        private string matricula;
        private double nota1;
        private double nota2;
        private double nota3;

        // 🟢 MÉTODOS PÚBLICOS

        public void RegistrarDatos()
        {
            nombre = Utilidades.LeerTexto("Ingrese nombre: ");
            matricula = Utilidades.LeerTexto("Ingrese matrícula: ");

            nota1 = Utilidades.LeerNota("Ingrese nota 1: ");
            nota2 = Utilidades.LeerNota("Ingrese nota 2: ");
            nota3 = Utilidades.LeerNota("Ingrese nota 3: ");
        }

        public double CalcularPromedio()
        {
            return (nota1 + nota2 + nota3) / 3;
        }

        public void MostrarResumen()
        {
            double promedio = CalcularPromedio();
            string estatus = DeterminarEstatus(promedio);

            Console.WriteLine("\n===== RESUMEN =====");
            Console.WriteLine($"Nombre: {nombre}");
            Console.WriteLine($"Matrícula: {matricula}");
            Console.WriteLine($"Nota 1: {nota1}");
            Console.WriteLine($"Nota 2: {nota2}");
            Console.WriteLine($"Nota 3: {nota3}");
            Console.WriteLine($"Promedio: {promedio:F2}");
            Console.WriteLine($"Estatus: {estatus}");
        }

        // 🔴 MÉTODOS PRIVADOS

        private bool ValidarNota(double nota)
        {
            return nota >= 0 && nota <= 100;
        }

        private string DeterminarEstatus(double promedio)
        {
            return promedio >= 70 ? "Aprobado" : "Reprobado";
        }

        // 🟡 MÉTODO INTERNAL (demostrativo)
        internal string ObtenerMatricula()
        {
            return matricula;
        }
    }
}