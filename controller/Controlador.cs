using System;

namespace Safari
{
    // Controlador que actúa de intermediario entre la vista y la simulación (clase Safari).
    public class Controlador
    {
        // Instancia de la simulación
        private Safari safari;
        // Marca si la simulación ya fue preparada/iniciada
        public bool simulacionIniciada { get; private set; } = false;
        // Marca si está en modo autoplay
        public bool autoPlay { get; private set; } = false;

        // Constructor: crea la instancia de Safari
        public Controlador()
        {
            safari = new Safari();
        }

        // Prepara la simulación: crea la matriz por defecto y la llena aleatoriamente.
        // No arranca el autoplay, solo deja todo listo.
        public void prepararSimulacion()
        {
            safari.crearMatrizPorDefecto();
            safari.poblarAleatoriamente();
            simulacionIniciada = true;
        }

        // Avanza un paso manual de la simulación (plantas, herbívoros, carnívoros).
        // No hace nada si no está preparada la simulación.
        public void darPaso()
        {
            if (!simulacionIniciada) return;
            safari.darUnPasoCompleto();
        }

        // Inicia el autoplay; la vista pasa un callback que se llamará tras cada paso
        // para que la UI se refresque. Si ya está en autoplay o no hay simulación, no hace nada.
        public void iniciarAutoplay(Action onStepCompleted)
        {
            if (!simulacionIniciada) return;
            if (autoPlay) return;
            autoPlay = true;

            safari.iniciarAutoplay(() =>
            {
                // Safari llama este callback desde el hilo de fondo.
                // Aquí reenviamos la notificación a la vista.
                onStepCompleted?.Invoke();

                // Si Safari ha acabado por dentro (no quedan vivos o solo plantas),
                // desactivamos la bandera de autoplay para que la vista lo sepa.
                if (safari.estaSinVivos() || safari.tableroLlenoDePlantas())
                {
                    autoPlay = false;
                }
            });
        }

        // Detiene el autoplay
        public void detenerAutoplay()
        {
            safari.detenerAutoplay();
            autoPlay = false;
        }

        // Getters sencillos para que la vista pueda preguntar el estado del tablero
        public string getSer(int fila, int col) => safari.getSerString(fila, col);
        public int getFilas() => safari.getFilas();
        public int getColumnas() => safari.getColumnas();
        public int getPasos() => safari.getPasos();
        public int getTotalLeones() => safari.getTotalLeones();
        public int getTotalGacelas() => safari.getTotalGacelas();
        public int getTotalPlantas() => safari.getTotalPlantas();
    }
}
