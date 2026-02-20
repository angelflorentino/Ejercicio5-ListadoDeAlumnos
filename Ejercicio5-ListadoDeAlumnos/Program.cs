// See https://aka.ms/new-console-template for more information

    ﻿using System;

namespace Ejercicio5_ListadoDeAlumnos
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Alumno> alumnos = new List<Alumno>();

            // 8 alumnos de ejemplo
            Alumno alumno1 = new Alumno("Juan", "Pérez", new DateTime(2000, 5, 15), 8.5 );
            Alumno alumno2 = new Alumno("María", "Gómez", new DateTime(1999, 10, 20), 9.2) ;
            Alumno alumno3 = new Alumno("Carlos", "López", new DateTime(2001, 3, 10), 7.8) ;
            Alumno alumno4 = new Alumno("Ana", "Martínez", new DateTime(2000, 8, 5), 9.0) ;
            Alumno alumno5 = new Alumno("Luis", "García", new DateTime(1998, 12, 25), 6.5) ;
            Alumno alumno6 = new Alumno("Sofía", "Rodríguez", new DateTime(2002, 1, 30), 8.0) ;
            Alumno alumno7 = new Alumno("Diego", "Fernández", new DateTime(1999, 6, 18), 7.2) ;
            Alumno alumno8 = new Alumno("Lucía", "Sánchez", new DateTime(2001, 11, 12), 9.5);

            alumnos.Add(alumno1);
            alumnos.Add(alumno2);    
            alumnos.Add(alumno3);
            alumnos.Add(alumno4);
            alumnos.Add(alumno5);
            alumnos.Add (alumno6);
            alumnos.Add(alumno7);
            alumnos.Add(alumno8);

            // Mostrar la información de cada alumno
            foreach (Alumno alumno in alumnos)
            {
                Console.WriteLine($"Nombre: {alumno.Nombre} {alumno.Apellido}");
                Console.WriteLine($"Fecha de Nacimiento: {alumno.FechaNacimiento.ToShortDateString()}");
                Console.WriteLine($"Calificación: {alumno.Calificacion}");
                Console.WriteLine();
            }

            // Menu para filtrar por apellido, fecha de nacimiento o calificación. O mostrar el promedio de todas las calificaciones

            String opcion;
            Console.WriteLine("Menú:");
            Console.WriteLine("1. Filtrar por apellido");
            Console.WriteLine("2. Filtrar por fecha de nacimiento");
            Console.WriteLine("3. Filtrar por calificación");
            Console.WriteLine("4. Mostrar promedio de calificaciones");
            Console.WriteLine("5. Salir");
            Console.WriteLine("Ingrese su opción: ");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.WriteLine("Ingrese el apellido a filtrar: ");
                    String apellido = Console.ReadLine();
                    var alumnosFiltradosApellido = alumnos.Where(a => a.Apellido.Equals(apellido, StringComparison.OrdinalIgnoreCase));
                    foreach (Alumno alumno in alumnosFiltradosApellido)
                    {
                        Console.WriteLine($"Nombre: {alumno.Nombre} {alumno.Apellido}");
                        Console.WriteLine($"Fecha de Nacimiento: {alumno.FechaNacimiento.ToLocalTime()}");
                        Console.WriteLine($"Calificación: {alumno.Calificacion}");
                        Console.WriteLine();
                    }
                    break;
                case "2":
                    Console.WriteLine("Ingrese la fecha de nacimiento a filtrar (dd/MM/yyyy): ");
                    DateTime fechaNacimiento;
                    if (DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out fechaNacimiento))
                    {
                        var alumnosFiltradosFecha = alumnos.Where(a => a.FechaNacimiento.Date == fechaNacimiento.Date);
                        foreach (Alumno alumno in alumnosFiltradosFecha)
                        {
                            Console.WriteLine($"Nombre: {alumno.Nombre} {alumno.Apellido}");
                            Console.WriteLine($"Fecha de Nacimiento: {alumno.FechaNacimiento.ToShortDateString()}");
                            Console.WriteLine($"Calificación: {alumno.Calificacion}");
                            Console.WriteLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Fecha no válida.");
                    }
                    break;
                case "3":
                    Console.WriteLine("Ingrese la calificación a filtrar: ");
                    double calificacion;
                    if (double.TryParse(Console.ReadLine(), out calificacion))
                    {
                        var alumnosFiltradosCalificacion = alumnos.Where(a => a.Calificacion >= calificacion);
                        foreach (Alumno alumno in alumnosFiltradosCalificacion)
                        {
                            Console.WriteLine($"Nombre: {alumno.Nombre} {alumno.Apellido}");
                            Console.WriteLine($"Fecha de Nacimiento: {alumno.FechaNacimiento.ToShortDateString()}");
                            Console.WriteLine($"Calificación: {alumno.Calificacion}");
                            Console.WriteLine();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Calificación no válida.");
                    }
                    break;
                case "4":
                    double promedio = alumnos.Average(a => a.Calificacion);
                    Console.WriteLine("Promedio de calificaciones: " + promedio);
                    break;
                case "5":
                    Console.WriteLine("Saliendo del programa...");
                    break;
            }
            

        }

    }
}