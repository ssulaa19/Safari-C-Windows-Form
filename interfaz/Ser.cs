namespace Safari
{
    /// <summary>
    /// Interfaz que define el comportamiento mínimo de un ser dentro del safari.
    /// </summary>
    public interface Ser
    {
        /// Intento de reproducción del ser.
        /// /// Debe crear o marcar la creación de otro ser si las condiciones lo permiten.
        void reproducirse();

        /// Comprueba si hay un hueco libre alrededor del ser.
        /// Devuelve true si existe al menos una casilla vacía
        bool hayHuecoAlrededor();

        /// Ejecuta la acción del ser en su turno.
        /// Recibe la matriz completa del safari y la posición actual (fila Y, columna X).
        /// Aquí el ser puede moverse, reproducirse, alimentarse, etc.
        void ejecuta(Ser[,] safari, int posicionY, int posicionX);
    }

}
