using System;

namespace Safari
{
    // Clase base para animales del safari.
    // Es abstracta: define comportamiento y estado común, pero no se instancia directamente.
    public abstract class Animal : Ser
    {
        // Nivel de hambre del animal
        protected int hambre;
        // Contador de turnos que lleva sin comer
        protected int pasosSinComer;
        // Contador de pasos/turnos totales (para controlar reproducirse, etc.)
        protected int paso;
        // Posición X (columna) dentro del safari
        protected int posicionX;
        // Posición Y (fila) dentro del safari
        protected int posicionY;
        // Referencia a la matriz que contiene todos los seres
        protected Ser[,] safari;
        // Nombre del animal (para mostrar en pantalla)
        protected string nombre;
        // Marca si ya se ha movido este turno (evita moverlo dos veces)
        protected bool seHaMovido;

        // Constructor: inicializa nombre y valores por defecto
        public Animal(string nombre)
        {
            this.nombre = nombre;
            this.hambre = 0;
            this.pasosSinComer = 0;
            this.paso = 0;
            this.seHaMovido = false;
        }

        // Métodos abstractos que cada animal concreto debe implementar:
        // buscaMovimiento: decide a dónde moverse o qué hacer
        public abstract void buscaMovimiento();
        // hayComida: devuelve true si hay alimento disponible cerca
        public abstract bool hayComida();
        // comer: realiza la acción de comer en la posición dada
        public abstract void comer(int posY, int posX);
        // mover: mueve al animal a la posición indicada
        public abstract void mover(int posY, int posX);

        // Reproducción por defecto no hace nada; las subclases pueden sobreescribirla
        public virtual void reproducirse() { }

        // Comprueba si hay al menos un hueco libre alrededor (izq, dcha, arriba, abajo)
        public virtual bool hayHuecoAlrededor()
        {
            int filas = safari.GetLength(0);
            int columnas = safari.GetLength(1);

            return
                (posicionX - 1 >= 0 && safari[posicionY, posicionX - 1] == null) ||
                (posicionX + 1 < columnas && safari[posicionY, posicionX + 1] == null) ||
                (posicionY - 1 >= 0 && safari[posicionY - 1, posicionX] == null) ||
                (posicionY + 1 < filas && safari[posicionY + 1, posicionX] == null);
        }

        // Método que se llama cada turno para que el animal actúe.
        // Recibe la matriz completa y su posición actual.
        public virtual void ejecuta(Ser[,] safari, int posY, int posX)
        {
            // Guardamos referencias y posición
            this.safari = safari;
            this.posicionX = posX;
            this.posicionY = posY;
            // Marcamos que todavía no se ha movido este turno
            seHaMovido = false;

            // Aumentamos el contador global de pasos para este animal
            paso++;
            // Si lleva demasiados turnos sin comer, muere (se borra de la matriz)
            if (pasosSinComer >= 3)
            {
                // muere de hambre
                safari[posicionY, posicionX] = null;
                return;
            }

            // Reproducción periódica: herbívoros cada 4 pasos, carnívoros cada 6 pasos
            if ((this is AnimalHerbivoro && paso % 4 == 0) ||
                (this is AnimalCarnivoro && paso % 6 == 0))
            {
                reproducirse();
            }

            // Si no se ha movido aún, buscamos movimiento (comer/moverse)
            if (!seHaMovido)
            {
                buscaMovimiento();
            }
        }

        // Devuelve el nombre para impresión
        public override string ToString()
        {
            return nombre;
        }
    }
}
