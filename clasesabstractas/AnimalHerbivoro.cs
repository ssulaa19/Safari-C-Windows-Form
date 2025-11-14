using System;

namespace Safari
{
    // Clase base para herbívoros.
    // Define cómo buscan comida y cómo se mueven/comen.
    public abstract class AnimalHerbivoro : Animal
    {
        // Generador aleatorio para decidir direcciones.
        private static readonly Random r = new Random();

        // Constructor: solo pasa el nombre a la clase base.
        public AnimalHerbivoro(string nombre) : base(nombre)
        {
        }

        // Busca movimiento en su turno: intenta comer si hay planta,
        // si no puede comer intenta moverse a un hueco libre.
        public override void buscaMovimiento()
        {
            bool haComido = false;

            // Si hay comida cerca intentamos comer.
            if (hayComida())
            {
                // Probamos hasta 10 intentos buscando una planta en una dirección aleatoria.
                int intentos = 0;
                while (!haComido && intentos < 10)
                {
                    int mov = r.Next(4);
                    switch (mov)
                    {
                        case 0:
                            // Derecha: si dentro del mapa y hay Planta, la comemos.
                            if (posicionX + 1 < safari.GetLength(1) && safari[posicionY, posicionX + 1] is Planta)
                            {
                                comer(posicionY, posicionX + 1);
                                haComido = true;
                            }
                            break;
                        case 1:
                            // Izquierda
                            if (posicionX - 1 >= 0 && safari[posicionY, posicionX - 1] is Planta)
                            {
                                comer(posicionY, posicionX - 1);
                                haComido = true;
                            }
                            break;
                        case 2:
                            // Arriba
                            if (posicionY - 1 >= 0 && safari[posicionY - 1, posicionX] is Planta)
                            {
                                comer(posicionY - 1, posicionX);
                                haComido = true;
                            }
                            break;
                        case 3:
                            // Abajo
                            if (posicionY + 1 < safari.GetLength(0) && safari[posicionY + 1, posicionX] is Planta)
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
                // Mientras haya hueco alrededor y no se haya movido, probamos hasta 10 intentos.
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
                // Si no ha comido y ha intentado moverse, aumentamos los pasos sin comer.
                pasosSinComer++;
            }
        }

        // Comprueba si hay planta en alguna casilla alrededor (izq, dcha, arriba, abajo).
        public override bool hayComida()
        {
            return (posicionX - 1 >= 0 && safari[posicionY, posicionX - 1] is Planta) ||
                   (posicionX + 1 < safari.GetLength(1) && safari[posicionY, posicionX + 1] is Planta) ||
                   (posicionY - 1 >= 0 && safari[posicionY - 1, posicionX] is Planta) ||
                   (posicionY + 1 < safari.GetLength(0) && safari[posicionY + 1, posicionX] is Planta);
        }

        // Comer: resetea pasosSinComer y mueve al herbívoro a la posición de la planta,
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

        // Mover sin comer: incrementa pasosSinComer, mueve el animal y marca que se ha movido.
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
