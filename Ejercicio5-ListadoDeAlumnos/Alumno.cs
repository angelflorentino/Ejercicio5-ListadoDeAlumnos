using System;
using System.Collections.Generic;
using System.Text;

namespace Ejercicio5_ListadoDeAlumnos
{
    public class Alumno
    {

        private string nombre;
        private string apellido;
        private DateTime fechaNacimiento;
        private double calificacion;

        public Alumno(string nombre, string apellido, DateTime fechaNacimiento, double calificacion)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.fechaNacimiento = fechaNacimiento;
            this.calificacion = calificacion;
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }

        public DateTime FechaNacimiento
        {
            get { return fechaNacimiento; }
            set { fechaNacimiento = value; }
        }

        public double Calificacion
        {
            get { return calificacion; }
            set { calificacion = value; }
        }



    }
}
