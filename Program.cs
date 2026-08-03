using System;

namespace EmpresaUNI
{
    class Program
    {
        static void Main(string[] args)
        {
            MostrarTabla(
                "PUESTOS",
                new string[] { "noPuesto", "Puesto", "Descripción" },
                new int[] { 10, 20, 40 },
                3);

            MostrarTabla(
                "CENTRO DE TRABAJO",
                new string[] { "noCentro", "Nombre del Centro", "Ciudad" },
                new int[] { 10, 25, 20 },
                3);

            MostrarTabla(
                "EMPLEADO",
                new string[] { "noEmpleado", "Nombre", "Apellido P.", "Apellido M.", "Fecha Nac.", "RFC", "Centro", "Puesto", "Directivo" },
                new int[] { 12, 12, 14, 14, 14, 15, 10, 10, 11 },
                3);

            MostrarTabla(
                "DIRECTIVOS",
                new string[] { "noEmpleado", "Centro Supervisa", "Prest. Combustible" },
                new int[] { 12, 22, 22 },
                3);

            Console.WriteLine("\nPresiona ENTER para salir...");
            Console.ReadLine();
        }

        static void MostrarTabla(string titulo, string[] encabezados, int[] ancho, int filas)
        {
            Console.WriteLine();
            Console.WriteLine("TABLA: " + titulo);

            // Línea superior
            Console.Write("+");
            foreach (int a in ancho)
                Console.Write(new string('-', a) + "+");
            Console.WriteLine();

            // Encabezados
            Console.Write("|");
            for (int i = 0; i < encabezados.Length; i++)
                Console.Write(encabezados[i].PadRight(ancho[i]) + "|");
            Console.WriteLine();

            // Línea divisoria
            Console.Write("+");
            foreach (int a in ancho)
                Console.Write(new string('-', a) + "+");
            Console.WriteLine();

            // Filas vacías
            for (int f = 0; f < filas; f++)
            {
                Console.Write("|");
                foreach (int a in ancho)
                    Console.Write(new string(' ', a) + "|");
                Console.WriteLine();

                Console.Write("+");
                foreach (int a in ancho)
                    Console.Write(new string('-', a) + "+");
                Console.WriteLine();
            }
        }
    }
}