using System;

namespace GuiaEjercitacion1___AyelénAgueroGarcia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Ejercicio D
            /*Figuras.ICalculable figura =  new Figuras.Circulo(5);
            Console.WriteLine(figura.Descripcion() + " Area: " + figura.Calcular());
            */

            //Ejercicio E
            EjercicioE.Veterinaria vet = new EjercicioE.Veterinaria();

            EjercicioE.Perro perro1 = new EjercicioE.Perro("firulais", "canino");
            EjercicioE.Gato gato1 = new EjercicioE.Gato("atun", "felino");
            EjercicioE.Perro perro2 = new EjercicioE.Perro("pancho", "canino");
            EjercicioE.Gato gato2 = new EjercicioE.Gato("negra", "felino");

            Console.WriteLine("\n---Nuevos pacientes---");
            vet.AgregarAnimal(perro1);
            vet.AgregarAnimal(gato1);
            vet.AgregarAnimal(perro2);
            vet.AgregarAnimal(gato2);

            Console.WriteLine("\n");
            vet.MostrarPacientes();

            Console.WriteLine("\n---Entrenamiento---");
            perro1.Entrenar("Hacerse el muerto");
            perro2.Entrenar("Dar la pata");

            Console.WriteLine("\n---Vacunación---");
            vet.VacunarTodos("Antirrabica");

        }

    }

}
