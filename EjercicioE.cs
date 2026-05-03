using System;
using System.Collections.Generic;

namespace GuiaEjercitacion1___AyelénAgueroGarcia
{
    internal class EjercicioE
    {
        public interface IVacunable
        {
            bool EstaVacunado { get; }
            void Vacunar(string vacuna);
        }
        public interface IEntrenable
        {
            string NivelEntrenamiento { get; }
            void Entrenar(string ejercicio);
        }
        public abstract class Animal
        {
            public string nombre { get; private set; }
            public string especie { get; private set; }

            public Animal(string nombre, string especie)
            {
                this.nombre = nombre;
                this.especie = especie;
            }

            public abstract void Hablar();

            public virtual string Descripcion()
            {
                return $"nombre {nombre}, especie {especie}";
            }

        }

        public class Perro : Animal, IVacunable, IEntrenable
        {
            public Perro(string nombre, string especie)
            : base(nombre, especie) { }
            public bool EstaVacunado { get; private set; }
            public void Vacunar(string vacuna)
            {
                EstaVacunado = true;
                Console.WriteLine($" {nombre} fue vacunado con {vacuna}");
            }

            public string NivelEntrenamiento { get; private set; } = "Basico";
            public void Entrenar(string ejercicio)
            {
                Console.WriteLine($"{nombre} entreno: {ejercicio}");
                NivelEntrenamiento = "Avanzado";
            }

            public override void Hablar()
            {
                Console.WriteLine($" Su nombre es {nombre} y dice: ¡Guau!");
            }
        }
        public class Gato : Animal, IVacunable
        {
            public Gato(string nombre, string especie)
            : base(nombre, especie)
            {
            }
            public bool EstaVacunado { get; private set; }
            public void Vacunar(string vacuna)
            {
                EstaVacunado = true;
                Console.WriteLine($"{nombre} fue vacunado con {vacuna}");
            }

            public override void Hablar()
            {
                Console.WriteLine($"Su nombre es {nombre} y dice: ¡Miau!");
            }
        }

        public class Veterinaria
        {
            private List<Animal> pacientes = new List<Animal>();

            public void AgregarAnimal(Animal a)
            {
                pacientes.Add(a);
                Console.WriteLine($"{a.nombre} fue agregado con éxito a la lista");
            }

            public void MostrarPacientes()
            {
                Console.WriteLine("---Lista de Pacientes de la veterinaria---");
                foreach (Animal a in pacientes)
                {
                    Console.WriteLine(a.Descripcion());
                    a.Hablar();
                }
            }

            public void VacunarTodos(string vacuna)
            {
                Console.WriteLine($"\n Aplicando vacuna: {vacuna}");
                foreach (Animal a in pacientes)
                {
                    if (a is IVacunable v)
                    {
                        v.Vacunar(vacuna);
                    }
                    else
                    {
                        Console.WriteLine($"{a.nombre} no puede ser vacunado");
                    }
                }
            }
        }
    }
}
