namespace GuiaEjercitacion1___AyelénAgueroGarcia
{
    internal class EjercicioB
    {
        //Ejercicio B
        //B1 Clase abstracta y polimorfismo
        //Imprime Color rojo, área 78.5 (producto de 3.14 * 5 * 5)
        // Imprime Color azul, área 16 (producto de 4 * 4 = 16) 
        // Por que llama al metodo Mostrar() que imprime el color y resultado del metodo area, que calcula el total de acuerdo al valor hardcodeado. Cada clase sobrescribe (override) el método Area. 
        //B2. Lista polimórfica con interfaz
        //Imprime: Rex, dice: Guau!
        //Imprime: Misi, dice: Miau!
        //Imprime: Bobi, dice: Guau!
        //No porque la lista es de tipo List<ISonido> y la clase Animal no implementa la interfaz ISonido, al contrario de perro y gato que son objetos de clase que si la implentan.
        //B3. virtual y override — polimorfismo de herencia
        //Imprime: Ford: nafta
        //Imprime: Toyota: diesel
        //Imprime: Tesla:electrico
        //Sucedería que el método va devolver nafta como tipo de motor de todos los vehiculos, porque la clase Vehiculo sería el que se ejecuta cuando se llame al metodo TipoMotor()
    }
}
