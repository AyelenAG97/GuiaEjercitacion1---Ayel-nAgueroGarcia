namespace GuiaEjercitacion1___AyelénAgueroGarcia
{
    internal class EjercicioC
    {
        //SECCIÓN C — DETECTAR EL ERROR
        //C.1
        // El error es que no se utiliza un override para reedifinir los valores que ejecutara el metodo Calcular, siendo que es un metodo abstracto definido en la clase Forma
        // Se corrige agregando un override al método Calcular()
        //C2.
        //El error es que el atributo saldo es private en la clase padre CuentaBancaria y no se puede acceder directamente desde la clase hija CuentaCorriente.
        //Se puede corregir cambiando el atributo de private a public. (public decimal saldo)
        //C.3
        //El error es que la interfaz tiene tres métodos pero solo implentanta el método guardar pero no el de cargar y estaGuardado. 
        // El documento para compilar precisa aplicar los dos métodos que faltan (Cargar y estaGuardado)

    }
}