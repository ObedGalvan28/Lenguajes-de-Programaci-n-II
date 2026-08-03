using System;
using System.Collections.Generic;

namespace EmpresaUNI
{
    class Puesto
    {
        public int NoPuesto;
        public string Nombre;
        public string Descripcion;
    }

    class CentroTrabajo
    {
        public int NoCentro;
        public string NombreCentro;
        public string Ciudad;
    }

    class Empleado
    {
        public int NoEmpleado;
        public string Nombre;
        public string ApellidoP;
        public string ApellidoM;
        public DateTime FechaNacimiento;
        public string RFC;
        public Puesto Puesto;
        public CentroTrabajo Centro;
        public bool Directivo;

        public virtual void Mostrar()
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine("Número: " + NoEmpleado);
            Console.WriteLine("Nombre: " + Nombre + " " + ApellidoP + " " + ApellidoM);
            Console.WriteLine("Fecha Nacimiento: " + FechaNacimiento.ToShortDateString());
            Console.WriteLine("RFC: " + RFC);
            Console.WriteLine("Puesto: " + Puesto.Nombre);
            Console.WriteLine("Centro: " + Centro.NombreCentro);
            Console.WriteLine("Ciudad: " + Centro.Ciudad);
            Console.WriteLine("Directivo: " + (Directivo ? "Sí" : "No"));
        }
    }

    class Directivo : Empleado
    {
        public int NumeroCentroSupervisa;
        public bool PrestacionCombustible;

        public override void Mostrar()
        {
            base.Mostrar();
            Console.WriteLine("Centro que supervisa: " + NumeroCentroSupervisa);
            Console.WriteLine("Prestación Combustible: " + (PrestacionCombustible ? "Sí" : "No"));
        }
    }

    class Program
    {
        static List<Empleado> empleados = new List<Empleado>();

        static void Main(string[] args)
        {
            Puesto programador = new Puesto
            {
                NoPuesto = 1,
                Nombre = "Programador",
                Descripcion = "Desarrolla aplicaciones"
            };

            Puesto analista = new Puesto
            {
                NoPuesto = 2,
                Nombre = "Analista",
                Descripcion = "Analiza requerimientos"
            };

            Puesto gerente = new Puesto
            {
                NoPuesto = 3,
                Nombre = "Gerente",
                Descripcion = "Coordina personal"
            };

            CentroTrabajo norte = new CentroTrabajo
            {
                NoCentro = 1,
                NombreCentro = "Centro Norte",
                Ciudad = "Monterrey"
            };

            CentroTrabajo sur = new CentroTrabajo
            {
                NoCentro = 2,
                NombreCentro = "Centro Sur",
                Ciudad = "Guadalajara"
            };

            empleados.Add(new Empleado
            {
                NoEmpleado = 1,
                Nombre = "Carlos",
                ApellidoP = "Ramirez",
                ApellidoM = "Lopez",
                FechaNacimiento = new DateTime(1992, 3, 15),
                RFC = "RALC920315ABC",
                Puesto = programador,
                Centro = norte,
                Directivo = false
            });

            empleados.Add(new Empleado
            {
                NoEmpleado = 2,
                Nombre = "Maria",
                ApellidoP = "Gomez",
                ApellidoM = "Perez",
                FechaNacimiento = new DateTime(1995, 8, 11),
                RFC = "GOPM950811DEF",
                Puesto = analista,
                Centro = norte,
                Directivo = false
            });

            empleados.Add(new Directivo
            {
                NoEmpleado = 3,
                Nombre = "Ana",
                ApellidoP = "Martinez",
                ApellidoM = "Ruiz",
                FechaNacimiento = new DateTime(1984, 12, 30),
                RFC = "MARA841230JKL",
                Puesto = gerente,
                Centro = sur,
                Directivo = true,
                NumeroCentroSupervisa = 101,
                PrestacionCombustible = true
            });

            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("===== EMPRESA UNI =====");
                Console.WriteLine("1. Mostrar empleados");
                Console.WriteLine("2. Agregar empleado");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");

                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Clear();

                        foreach (Empleado e in empleados)
                        {
                            e.Mostrar();
                        }

                        Console.WriteLine();
                        Console.WriteLine("Presione ENTER para continuar...");
                        Console.ReadLine();
                        break;

                    case 2:

                        Empleado nuevo = new Empleado();

                        Console.Write("Número: ");
                        nuevo.NoEmpleado = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Nombre: ");
                        nuevo.Nombre = Console.ReadLine();

                        Console.Write("Apellido Paterno: ");
                        nuevo.ApellidoP = Console.ReadLine();

                        Console.Write("Apellido Materno: ");
                        nuevo.ApellidoM = Console.ReadLine();

                        Console.Write("RFC: ");
                        nuevo.RFC = Console.ReadLine();

                        nuevo.FechaNacimiento = DateTime.Today;
                        nuevo.Puesto = programador;
                        nuevo.Centro = norte;
                        nuevo.Directivo = false;

                        empleados.Add(nuevo);

                        Console.WriteLine("Empleado agregado correctamente.");
                        Console.WriteLine("Presione ENTER...");
                        Console.ReadLine();
                        break;

                    case 3:
                        Console.WriteLine("Programa finalizado.");
                        break;

                    default:
                        Console.WriteLine("Opción incorrecta.");
                        Console.ReadLine();
                        break;
                }

            } while (opcion != 3);
        }
    }
}