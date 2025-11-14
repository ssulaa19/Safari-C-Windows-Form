using System;

namespace Safari
{
    // Clase base para carnívoros.
    // Define cómo buscan presas y cómo se mueven/comen.
    public abstract class AnimalCarnivoro : Animal
    {
        // Generador aleatorio para elegir direcciones.
        private static readonly Random r = new Random();

        // Pasa el nombre a la clase base.
        public AnimalCarnivoro(string nombre) : base(nombre)
        {
        }

        // Decide la acción del animal en su turno:
        // primero intenta comer un herbívoro si hay cerca,
        // si no puede comer, intenta moverse a un hueco libre.
        public override void buscaMovimiento()
        {
            bool haComido = false;

            // Si hay comida cerca, intentamos atacar/come en hasta 10 intentos aleatorios.
            if (hayComida())
            {
                int intentos = 0;
                while (!haComido && intentos < 10)
                {
                    int mov = r.Next(4);
                    switch (mov)
                    {
                        case 0:
                            // Derecha: si hay un herbívoro a la derecha, lo come.
                            if (posicionX + 1 < safari.GetLength(1) && safari[posicionY, posicionX + 1] is AnimalHerbivoro)
                            {
                                comer(posicionY, posicionX + 1);
                                haComido = true;
                            }
                            break;
                        case 1:
                            // Izquierda
                            if (posicionX - 1 >= 0 && safari[posicionY, posicionX - 1] is AnimalHerbivoro)
                            {
                                comer(posicionY, posicionX - 1);
                                haComido = true;
                            }
                            break;
                        case 2:
                            // Arriba
                            if (posicionY - 1 >= 0 && safari[posicionY - 1, posicionX] is AnimalHerbivoro)
                            {
                                comer(posicionY - 1, posicionX);
                                haComido = true;
                            }
                            break;
                        case 3:
                            // Abajo
                            if (posicionY + 1 < safari.GetLength(0) && safari[posicionY + 1, posicionX] is AnimalHerbivoro)
                            {
                                comer(posicionY + 1, posicionX);
                                haComido = true;
                            }
                            break;
                    }
                    intentos++;
                }
            }

            // Si no ha comido, intenta moverse a un hueco libre.
            if (!haComido)
            {
                int intentos = 0;
                bool moved = false;
                // Mientras haya hueco alrededor y no se haya movido, probamos hasta 10 veces.
                while (hayHuecoAlrededor() && !moved && intentos < 10)
                {
                    int mov = r.Next(4);
                    switch (mov)
                    {
                        case 0:
                            // Mover a la derecha si está libre.
                            if (posicionX + 1 < safari.GetLength(1) && safari[posicionY, posicionX + 1] == null)
                            {
                                mover(posicionY, posicionX + 1);
                                moved = true;
                            }
                            break;
                        case 1:
                            // Mover a la izquierda si está libre.
                            if (posicionX - 1 >= 0 && safari[posicionY, posicionX - 1] == null)
                            {
                                mover(posicionY, posicionX - 1);
                                moved = true;
                            }
                            break;
                        case 2:
                            // Mover arriba si está libre.
                            if (posicionY - 1 >= 0 && safari[posicionY - 1, posicionX] == null)
                            {
                                mover(posicionY - 1, posicionX);
                                moved = true;
                            }
                            break;
                        case 3:
                            // Mover abajo si está libre.
                            if (posicionY + 1 < safari.GetLength(0) && safari[posicionY + 1, posicionX] == null)
                            {
                                mover(posicionY + 1, posicionX);
                                moved = true;
                            }
                            break;
                    }
                    intentos++;
                }
                // Si no ha comido y ha intentado moverse, aumentamos los turnos sin comer.
                pasosSinComer++;
            }
        }

        // Comprueba si hay un herbívoro en alguna casilla de alrededor.
        public override bool hayComida()
        {
            return (posicionX - 1 >= 0 && safari[posicionY, posicionX - 1] is AnimalHerbivoro) ||
                   (posicionX + 1 < safari.GetLength(1) && safari[posicionY, posicionX + 1] is AnimalHerbivoro) ||
                   (posicionY - 1 >= 0 && safari[posicionY - 1, posicionX] is AnimalHerbivoro) ||
                   (posicionY + 1 < safari.GetLength(0) && safari[posicionY + 1, posicionX] is AnimalHerbivoro);
        }

        // Comer: resetea pasosSinComer y mueve al carnívoro a la posición de la presa,
        // dejando su casilla anterior vacía.
        public override void comer(int posY, int posX)
        {
            pasosSinComer = 0;
            safari[this.posicionY, this.posicionX] = null;
            safari[posY, posX] = this;
            this.posicionY = posY;
            this.posicionX = posX;
            seHaMovido = true;
        }

        // Mover sin comer: incrementa pasosSinComer, mueve al animal y marca que se ha movido.
        public override void mover(int posY, int posX)
        {
            pasosSinComer++;
            safari[this.posicionY, this.posicionX] = null;
            safari[posY, posX] = this;
            this.posicionY = posY;
            this.posicionX = posX;
            seHaMovido = true;
        }
    }
}
