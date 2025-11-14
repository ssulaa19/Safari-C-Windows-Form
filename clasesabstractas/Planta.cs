using Safari;
using System.Runtime.ConstrainedExecution;

namespace Safari
{
    // Clase base para las plantas del safari.
    // No se puede instanciar directamente (es abstracta) y define comportamiento común.
    public abstract class Planta : Ser
    {
        // Nombre de la planta (por ejemplo "Arbusto")
        protected string nombre;
        // Referencia a la matriz del safari donde está la planta
        protected Ser[,] safari;
        // Coordenada Y (fila) dentro del safari
        protected int posicionY;
        // Coordenada X (columna) dentro del safari
        protected int posicionX;
        // Contador de pasos/turnos desde la última acción relevante
        protected int pasos;

        // Constructor: asigna el nombre y pone pasos a 0
        public Planta(string nombre)
        {
            this.nombre = nombre;
            pasos = 0;
        }

        // Intento de reproducirse: si hay hueco alrededor crea un Arbusto en la primera celda libre.
        // Si no hay hueco, no hace nada.
        public virtual void reproducirse()
        {
            if (!hayHuecoAlrededor()) return;

            bool seHaReproducido = false;
            int filas = safari.GetLength(0);
            int columnas = safari.GetLength(1);

            // Movimientos en las cuatro direcciones (derecha, izquierda, arriba, abajo)
            int[][] movimientos = new int[][]
            {
                new int[]{0,1}, new int[]{0,-1}, new int[]{-1,0}, new int[]{1,0}
            };

            // Recorremos las direcciones y si encontramos una casilla dentro de los límites y vacía,
            // colocamos un nuevo Arbusto y salimos.
            foreach (var m in movimientos)
            {
                int y = posicionY + m[0];
                int x = posicionX + m[1];
                if (y >= 0 && y < filas && x >= 0 && x < columnas && safari[y, x] == null)
                {
                    safari[y, x] = new Arbusto("Arbusto");
                    break;
                }
            }

            // Reiniciamos el contador de pasos tras reproducirse
            pasos = 0;
        }

        // Comprueba si hay al menos un hueco alrededor (izq, dcha, arriba, abajo).
        // Devuelve true si alguna de esas casillas existe y está libre (null).
        public virtual bool hayHuecoAlrededor()
        {
            int filas = safari.GetLength(0);
            int columnas = safari.GetLength(1);

            return (posicionX - 1 >= 0 && safari[posicionY, posicionX - 1] == null) ||
                   (posicionX + 1 < columnas && safari[posicionY, posicionX + 1] == null) ||
                   (posicionY - 1 >= 0 && safari[posicionY - 1, posicionX] == null) ||
                   (posicionY + 1 < filas && safari[posicionY + 1, posicionX] == null);
        }

        // Método que se llama cada turno para que la planta actúe.
        // Recibe la matriz del safari y su posición actual.
        // Aumenta el contador de pasos y cada 2 pasos intenta reproducirse.
        public virtual void ejecuta(Ser[,] safari, int posY, int posX)
        {
            this.safari = safari;
            this.posicionY = posY;
            this.posicionX = posX;

            pasos++;
            if (pasos % 2 == 0)
                reproducirse();
        }

        // Representación en texto: devuelve el nombre de la planta
        public override string ToString() => nombre;
    }
}
