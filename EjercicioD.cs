using System;

namespace GuiaEjercitacion1___AyelénAgueroGarcia
{
    internal class EjercicioD
    {
        public class Persona
        {
            public string Nombre { get; set; }
            public int Edad { get; set; }
            public Persona(string nombre, int edad)
            {
                Nombre = nombre;
                Edad = edad;
            }
            public virtual void Saludar()
            {
                Console.WriteLine("Hola, soy " + Nombre + ", tengo " + Edad + " años.");
            }
        }
        public class Estudiante : Persona
        {
            public string Carrera { get; set; }
            public Estudiante(string nombre, int edad, string carrera)
            : base(nombre, edad)
            {
                Carrera = carrera;
            }
            public override void Saludar()
            {
                Console.WriteLine("Soy " + Nombre + ", estudiante de " + Carrera + ".");
            }
        }
    }

    namespace Figuras
    {
        public interface ICalculable
        {
            double Calcular();
            string Descripcion();
        }
        public class Circulo : ICalculable
        {
            public double Radio { get; private set; }
            public Circulo(double radio)
            {
                Radio = radio;
            }
            public double Calcular()
            {
                return 3.14 * Radio * Radio;
            }
            public string Descripcion()
            {
                return "Circulo de radio " + Radio;
            }
        }
    }


}
