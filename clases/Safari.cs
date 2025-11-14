using Safari;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Safari
{
    // Clase que gestiona la simulación del safari: matriz, conteos y autoplay.
    public class Safari
    {
        // Matriz con todos los seres (null = casilla vacía)
        private Ser[,] safari;
        // Número de filas de la matriz
        private int totalFilas;
        // Número de columnas de la matriz
        private int totalColumnas;
        // Contadores de tipos
        private int totalLeones;
        private int totalGacelas;
        private int totalPlantas;
        // Contador de pasos/turnos de la simulación
        private int pasos;
        // Generador aleatorio para poner seres al azar
        private readonly Random rnd = new Random();

        // Control para el modo autoplay (ejecución automática)
        private CancellationTokenSource hiloAutoPlay;
        private Task tareaAutoPlay;

        // Constructor: inicializa todo a cero / null
        public Safari()
        {
            safari = null;
            totalFilas = totalColumnas = totalLeones = totalGacelas = totalPlantas = pasos = 0;
        }

        // Crea la matriz por defecto (15x30) y reinicia contadores
        public void crearMatrizPorDefecto()
        {
            totalFilas = 15;
            totalColumnas = 30;
            safari = new Ser[totalFilas, totalColumnas];
            totalLeones = totalGacelas = totalPlantas = 0;
            pasos = 0;
        }

        // Rellena la matriz aleatoriamente con porcentajes fijos de plantas/gacelas/leones
        public void poblarAleatoriamente()
        {
            if (safari == null) crearMatrizPorDefecto();

            int totalCeldas = totalFilas * totalColumnas;

            // Cantidades aproximadas según porcentaje del tablero
            int cntPlantas = (int)Math.Round(totalCeldas * 0.35);
            int cntGacelas = (int)Math.Round(totalCeldas * 0.10);
            int cntLeones = (int)Math.Round(totalCeldas * 0.03);

            // Limpiar la matriz antes de poblarla
            for (int i = 0; i < totalFilas; i++)
                for (int j = 0; j < totalColumnas; j++)
                    safari[i, j] = null;

            // Colocar plantas al azar hasta completar cntPlantas
            int colocadas = 0;
            while (colocadas < cntPlantas)
            {
                int i = rnd.Next(totalFilas);
                int j = rnd.Next(totalColumnas);
                if (safari[i, j] == null)
                {
                    safari[i, j] = new Arbusto("Arbusto");
                    colocadas++;
                }
            }

            // Colocar gacelas al azar
            colocadas = 0;
            while (colocadas < cntGacelas)
            {
                int i = rnd.Next(totalFilas);
                int j = rnd.Next(totalColumnas);
                if (safari[i, j] == null)
                {
                    safari[i, j] = new Gacela("Gacela");
                    colocadas++;
                }
            }

            // Colocar leones al azar
            colocadas = 0;
            while (colocadas < cntLeones)
            {
                int i = rnd.Next(totalFilas);
                int j = rnd.Next(totalColumnas);
                if (safari[i, j] == null)
                {
                    safari[i, j] = new Leon("Leon");
                    colocadas++;
                }
            }

            // Actualizar contadores según lo que tenemos en la matriz
            actualizarContadoresDesdeMatriz();
        }


        // Realiza un paso completo de la simulación:
        // primero actúan las plantas, luego los herbívoros, luego los carnívoros.
        public void darUnPasoCompleto()
        {
            if (safari == null) return;

            // Ejecutar turno de todas las plantas
            for (int i = 0; i < totalFilas; i++)
                for (int j = 0; j < totalColumnas; j++)
                    if (safari[i, j] != null && safari[i, j] is Planta)
                        safari[i, j].ejecuta(safari, i, j);

            // Ejecutar turno de todos los herbívoros
            for (int i = 0; i < totalFilas; i++)
                for (int j = 0; j < totalColumnas; j++)
                    if (safari[i, j] != null && safari[i, j] is AnimalHerbivoro)
                        safari[i, j].ejecuta(safari, i, j);

            // Ejecutar turno de todos los carnívoros
            for (int i = 0; i < totalFilas; i++)
                for (int j = 0; j < totalColumnas; j++)
                    if (safari[i, j] != null && safari[i, j] is AnimalCarnivoro)
                        safari[i, j].ejecuta(safari, i, j);

            // Contador de pasos y actualizar contadores
            pasos++;
            actualizarContadoresDesdeMatriz();
        }

        // Inicia un modo autoplay que hace pasos repetidos en un hilo aparte.
        // onStepCompleted es un callback para notificar a la vista tras cada paso.
        public void iniciarAutoplay(Action onStepCompleted)
        {
            if (safari == null) return;
            // Si ya hay una tarea en marcha, no arrancamos otra
            if (tareaAutoPlay != null && !tareaAutoPlay.IsCompleted) return;

            hiloAutoPlay = new CancellationTokenSource();
            var token = hiloAutoPlay.Token;

            tareaAutoPlay = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    // Parar si no queda nadie vivo o si solo hay plantas
                    if (estaSinVivos() || tableroLlenoDePlantas())
                        break;

                    darUnPasoCompleto();

                    // avisamos a quien pase el callback para que refresque UI
                    onStepCompleted?.Invoke();

                    try { await Task.Delay(1000, token); }
                    catch (TaskCanceledException) { break; }
                }
            }, token);
        }

        // Para el autoplay si está corriendo
        public void detenerAutoplay()
        {
            if (hiloAutoPlay != null && !hiloAutoPlay.IsCancellationRequested)
                hiloAutoPlay.Cancel();
        }

        // Métodos para la vista / controller

        // Devuelve una cadena que representa el ser en la casilla (para mostrar en UI)
        public string getSerString(int fila, int columna)
        {
            if (safari == null) return "Tierra";
            if (fila < 0 || fila >= totalFilas || columna < 0 || columna >= totalColumnas) return "Tierra";
            var s = safari[fila, columna];
            if (s == null) return "Tierra";
            // Comprobamos tipos conocidos para devolver nombres exactos
            if (s is Leon) return "Leon";
            if (s is Gacela) return "Gacela";
            if (s is Arbusto) return "Arbusto";

            // Si es otro tipo, devolvemos el nombre de la clase
            return s.GetType().Name;
        }

        // Getters sencillos
        public int getFilas() => totalFilas;
        public int getColumnas() => totalColumnas;
        public int getPasos() => pasos;
        public int getTotalLeones() => totalLeones;
        public int getTotalGacelas() => totalGacelas;
        public int getTotalPlantas() => totalPlantas;

        // Comprueba si el tablero está vacío (sin seres)
        public bool estaSinVivos()
        {
            if (safari == null) return true;
            for (int i = 0; i < totalFilas; i++)
                for (int j = 0; j < totalColumnas; j++)
                    if (safari[i, j] != null) return false;
            return true;
        }

        // Comprueba si todas las casillas están ocupadas por plantas (no quedan animales)
        public bool tableroLlenoDePlantas()
        {
            if (safari == null) return false;
            for (int i = 0; i < totalFilas; i++)
                for (int j = 0; j < totalColumnas; j++)
                {
                    var s = safari[i, j];
                    if (s == null) return false;
                    if (!(s is Planta)) return false;
                }
            return true;
        }

        // Recalcula los contadores de leones, gacelas y plantas leyendo la matriz
        private void actualizarContadoresDesdeMatriz()
        {
            int le = 0, ga = 0, pl = 0;
            if (safari == null) { totalLeones = totalGacelas = totalPlantas = 0; return; }
            for (int i = 0; i < totalFilas; i++)
                for (int j = 0; j < totalColumnas; j++)
                {
                    var s = safari[i, j];
                    if (s == null) continue;
                    if (s is Leon) le++;
                    else if (s is Gacela) ga++;
                    else if (s is Arbusto || s is Planta) pl++;
                }
            totalLeones = le;
            totalGacelas = ga;
            totalPlantas = pl;
        }
    }
}
