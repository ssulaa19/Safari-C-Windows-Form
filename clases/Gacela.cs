using System;

namespace Safari
{
    // Gacela: herbívoro concreto que intenta reproducirse en casillas libres alrededor.
    public class Gacela : AnimalHerbivoro
    {
        // Generador aleatorio para elegir direcciones al moverse o reproducirse.
        private static readonly Random r = new Random();
        // Pasa el nombre a la clase base.
        public Gacela(string nombre) : base(nombre) { }

        // Intento de reproducirse: si hay hueco alrededor, prueba hasta 10 veces
        // a poner otra Gacela en una casilla libre aleatoria.
        public override void reproducirse()
        {
            // Si no hay hueco alrededor no hace nada.
            if (!hayHuecoAlrededor()) return;
            int intentos = 0;
            bool seHaReproducido = false;
            // Probamos direcciones aleatorias hasta reproducirnos o agotar intentos.
            while (!seHaReproducido && intentos < 10)
            {
                int mov = r.Next(4);
                switch (mov)
                {
                    case 0:
                        // Derecha: si está dentro del mapa y libre, ponemos nueva Gacela.
                        if (posicionX + 1 < safari.GetLength(1) && safari[posicionY, posicionX + 1] == null)
                        {
                            safari[posicionY, posicionX + 1] = new Gacela("Gacela");
                            seHaReproducido = true;
                        }
                        break;
                    case 1:
                        // Izquierda
                        if (posicionX - 1 >= 0 && safari[posicionY, posicionX - 1] == null)
                        {
                            safari[posicionY, posicionX - 1] = new Gacela("Gacela");
                            seHaReproducido = true;
                        }
                        break;
                    case 2:
                        // Arriba
                        if (posicionY - 1 >= 0 && safari[posicionY - 1, posicionX] == null)
                        {
                            safari[posicionY - 1, posicionX] = new Gacela("Gacela");
                            seHaReproducido = true;
                        }
                        break;
                    case 3:
                        // Abajo
                        if (posicionY + 1 < safari.GetLength(0) && safari[posicionY + 1, posicionX] == null)
                        {
                            safari[posicionY + 1, posicionX] = new Gacela("Gacela");
                            seHaReproducido = true;
                        }
                        break;
                }
                intentos++;
            }
        }

        // Texto que representa a la gacela en la matriz, se usará para pintarla.
        public override string ToString() => "Gacela";
    }
}
