using System;

namespace Safari
{
    // León: carnívoro concreto.
    // Busca reproducirse en casillas libres alrededor de forma aleatoria.
    public class Leon : AnimalCarnivoro
    {
        // Aleatorio para elegir direcciones.
        private static readonly Random r = new Random();
        // Pasa el nombre a la clase base.
        public Leon(string nombre) : base(nombre) { }

        // Intento de reproducirse: si hay hueco alrededor probará hasta 10 veces
        // a colocar un nuevo Leon en una casilla libre adyacente.
        public override void reproducirse()
        {
            // Si no hay hueco alrededor no hace nada.
            if (!hayHuecoAlrededor()) return;

            int intentos = 0;
            bool seHaReproducido = false;

            // Probamos direcciones aleatorias hasta reproducirnos.
            while (!seHaReproducido && intentos < 10)
            {
                int mov = r.Next(4);
                switch (mov)
                {
                    case 0:
                        // Derecha: si está dentro del mapa y libre, ponemos un nuevo León.
                        if (posicionX + 1 < safari.GetLength(1) && safari[posicionY, posicionX + 1] == null)
                        {
                            safari[posicionY, posicionX + 1] = new Leon("Leon");
                            seHaReproducido = true;
                        }
                        break;
                    case 1:
                        // Izquierda
                        if (posicionX - 1 >= 0 && safari[posicionY, posicionX - 1] == null)
                        {
                            safari[posicionY, posicionX - 1] = new Leon("Leon");
                            seHaReproducido = true;
                        }
                        break;
                    case 2:
                        // Arriba
                        if (posicionY - 1 >= 0 && safari[posicionY - 1, posicionX] == null)
                        {
                            safari[posicionY - 1, posicionX] = new Leon("Leon");
                            seHaReproducido = true;
                        }
                        break;
                    case 3:
                        // Abajo
                        if (posicionY + 1 < safari.GetLength(0) && safari[posicionY + 1, posicionX] == null)
                        {
                            safari[posicionY + 1, posicionX] = new Leon("Leon");
                            seHaReproducido = true;
                        }
                        break;
                }
                intentos++;
            }
        }

        // Texto que representa al León en la matriz, se usará para pintarlo
        public override string ToString() => "Leon";
    }
}
