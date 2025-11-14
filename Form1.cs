using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Safari
{
    public partial class VentanaP : Form
    {
        // Controlador que maneja la lógica del safari
        private Controlador controlador;

        // Ruta a la carpeta 'img'
        private string rutaCarpetaImg;

        // Imágenes cargadas (sin usar Dictionary)
        private Image imgLeon;
        private Image imgGacela;
        private Image imgArbusto;
        private Image imgTierra;

        // Flag para evitar mostrar repetidamente el diálogo de fin de juego
        private bool finJuegoMostrado = false;

        public VentanaP()
        {
            InitializeComponent();

            controlador = new Controlador();

            // Ruta simple: desde la carpeta del exe hacia ../.. /img
            rutaCarpetaImg = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\img\\"));

            // Evitar parpadeos al repintar
            activarDoubleBuffer(panelSafari);

            // Enlazar botones a manejadores (nombres en español)
            btnPreparar.Click += prepararClick;
            bIniciar.Click += iniciarClick;
            bPaso.Click += pasoClick;
            bAuto.Click += autoClick;
            bPausar.Click += pausarClick;

            // Cuando cerramos la ventana, parar autoplay y liberar recursos
            this.FormClosing += ventanaFormClosing;

            // Asegurar Paint y que al redimensionar se invalide todo
            panelSafari.Paint += panelSafari_Paint;
            panelSafari.Resize += (s, e) => panelSafari.Invalidate(); // Al cambiar de tamaño la ventana, se refresca el safari 
        }

        // Load (ligado desde el Designer)
        private void VentanaP_Load(object sender, EventArgs e)
        {
            cargarImagenes();
            actualizarEstadoUi();
            panelSafari.Invalidate();
        }

        // Carga de imágenes
        private void cargarImagenes()
        {
            // Liberar imágenes anteriores si existen
            imgLeon?.Dispose();
            imgGacela?.Dispose();
            imgArbusto?.Dispose();
            imgTierra?.Dispose();

            // Rutas a los png
            string ficheroLeon = Path.Combine(rutaCarpetaImg, "Leon.png");
            string ficheroGacela = Path.Combine(rutaCarpetaImg, "Gacela.png");
            string ficheroArbusto = Path.Combine(rutaCarpetaImg, "Arbusto.png");
            string ficheroTierra = Path.Combine(rutaCarpetaImg, "Tierra.png");

            // Intentar cargar cada una; si falla, usar fallback
            imgLeon = CargarImagenSegura(ficheroLeon) ?? crearFallback("Leon");
            imgGacela = CargarImagenSegura(ficheroGacela) ?? crearFallback("Gacela");
            imgArbusto = CargarImagenSegura(ficheroArbusto) ?? crearFallback("Arbusto");
            imgTierra = CargarImagenSegura(ficheroTierra) ?? crearFallback("Tierra");
        }

        // Intenta cargar y clonar la imagen para no bloquear el archivo.
        // Devuelve null si no se puede cargar.
        private Image CargarImagenSegura(string ruta)
        {
            if (!File.Exists(ruta)) return null;
            try
            {
                using (Image tmp = Image.FromFile(ruta))
                {
                    return new Bitmap(tmp); // clon para que el fichero no quede bloqueado
                }
            }
            catch
            {
                return null;
            }
        }

        // Crear imagen sencilla con texto (cuando falta el png)
        private Image crearFallback(string texto)
        {
            Bitmap bmp = new Bitmap(64, 64);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(texto, SystemFonts.DefaultFont, Brushes.Black, new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
                g.DrawRectangle(Pens.DarkGray, 0, 0, bmp.Width - 1, bmp.Height - 1);
            }
            return bmp;
        }

        // Handlers botones
        private void prepararClick(object sender, EventArgs e)
        {
            controlador.prepararSimulacion();
            finJuegoMostrado = false; // reiniciar flag al preparar
            cargarImagenes();
            actualizarEstadoUi();
            panelSafari.Invalidate();
        }

        private void iniciarClick(object sender, EventArgs e)
        {
            controlador.prepararSimulacion();
            finJuegoMostrado = false; // reiniciar flag
            actualizarEstadoUi();
            panelSafari.Invalidate();
        }

        private void pasoClick(object sender, EventArgs e)
        {
            if (!controlador.simulacionIniciada) return;
            controlador.darPaso();
            actualizarEstadoUi();
            panelSafari.Invalidate();

            // Comprobar si el juego ha terminado tras este paso
            chequearFinJuego();
        }

        private void autoClick(object sender, EventArgs e)
        {
            if (!controlador.simulacionIniciada) return;
            if (controlador.autoPlay) return;

            controlador.iniciarAutoplay(() =>
            {
                // callback desde hilo fondo -> marshallear al hilo UI
                if (this.IsHandleCreated && !this.IsDisposed)
                {
                    try
                    {
                        this.BeginInvoke((Action)(() =>
                        {
                            panelSafari.Invalidate();
                            actualizarEstadoUi();

                            // Comprobar fin de juego desde el hilo UI
                            chequearFinJuego();
                        }));
                    }
                    catch { }
                }
            });

            actualizarEstadoUi();
        }

        private void pausarClick(object sender, EventArgs e)
        {
            controlador.detenerAutoplay();
            actualizarEstadoUi();
            panelSafari.Invalidate();
        }

        // Comprueba condiciones de fin y actúa
        private void chequearFinJuego()
        {
            if (finJuegoMostrado) return;

            int totalLeones = controlador.getTotalLeones();   // leones vivos
            int totalGacelas = controlador.getTotalGacelas(); // gacelas vivas
            int totalPlantas = controlador.getTotalPlantas(); // plantas presentes

            int totalSeres = totalLeones + totalGacelas + totalPlantas;

            int filas = controlador.getFilas();
            int columnas = controlador.getColumnas();

            bool tableroLlenoPlantas = false;
            if (filas > 0 && columnas > 0)
            {
                tableroLlenoPlantas = (totalPlantas == filas * columnas);
            }

            if (totalSeres == 0 || tableroLlenoPlantas)
            {
                finJuegoMostrado = true;

                try { controlador.detenerAutoplay(); } catch { }

                mostrarDialogoFinJuegoModal();
            }
        }

        // Muestra diálogo modal final
        private void mostrarDialogoFinJuegoModal()
        {
            Form dlg = new Form();
            dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
            dlg.ControlBox = false;
            dlg.MinimizeBox = false;
            dlg.MaximizeBox = false;
            dlg.ShowInTaskbar = false;
            dlg.StartPosition = FormStartPosition.CenterParent;
            dlg.ClientSize = new Size(350, 140);
            dlg.Text = "Fin del juego";

            Label lbl = new Label();
            lbl.AutoSize = false;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Text = "Se acabo, dale al boton para iniciar una nueva partida";
            lbl.Dock = DockStyle.Top;
            lbl.Height = 60;
            dlg.Controls.Add(lbl);

            Button btn = new Button();
            btn.Text = "Iniciar el safari";
            btn.Width = 140;
            btn.Height = 30;
            btn.Left = (dlg.ClientSize.Width - btn.Width) / 2;
            btn.Top = 70;
            dlg.Controls.Add(btn);

            bool permitirCerrar = false;

            btn.Click += (s, e) =>
            {
                permitirCerrar = true;
                dlg.DialogResult = DialogResult.OK;
                dlg.Close();
            };

            dlg.FormClosing += (s, e) =>
            {
                if (!permitirCerrar)
                {
                    e.Cancel = true;
                }
            };

            var res = dlg.ShowDialog(this);

            if (res == DialogResult.OK)
            {
                controlador.prepararSimulacion();
                finJuegoMostrado = false;
                cargarImagenes();
                actualizarEstadoUi();
                panelSafari.Invalidate();
            }
        }

        // Pintado del panel Safari (usa variables de imagen en vez de Dictionary)
        private void panelSafari_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(panelSafari.BackColor);

            // Mensaje cuando no hay safari generado
            if (!controlador.simulacionIniciada)
            {
                string mensaje = "Dale a iniciar para empezar";
                StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(mensaje, this.Font, Brushes.Black, new RectangleF(0, 0, panelSafari.Width, panelSafari.Height), sf);
                return;
            }

            int filas = controlador.getFilas();
            int columnas = controlador.getColumnas();

            if (filas <= 0 || columnas <= 0) return;

            float anchoCelda = (float)panelSafari.Width / columnas;
            float altoCelda = (float)panelSafari.Height / filas;

            for (int i = 0; i < filas; i++)
            {
                for (int j = 0; j < columnas; j++)
                {
                    string texto = controlador.getSer(i, j);
                    if (string.IsNullOrEmpty(texto)) texto = "Tierra";

                    RectangleF dest = new RectangleF(j * anchoCelda, i * altoCelda, anchoCelda, altoCelda);

                    Image img = SeleccionarImagenPorTexto(texto);

                    if (img != null)
                    {
                        g.DrawImage(img, dest);
                    }
                    else
                    {
                        g.FillRectangle(Brushes.Beige, dest);
                    }

                    g.DrawRectangle(Pens.LightGray, dest.X, dest.Y, dest.Width, dest.Height);
                }
            }
        }

        // Selecciona la imagen correspondiente según el texto
        private Image SeleccionarImagenPorTexto(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return imgTierra;
            switch (texto)
            {
                case "Leon": return imgLeon ?? imgTierra;
                case "Gacela": return imgGacela ?? imgTierra;
                case "Arbusto": return imgArbusto ?? imgTierra;
                case "Tierra": return imgTierra;
                default: return imgTierra;
            }
        }

        // Cerrar, parar autoplay y liberar imágenes
        private void ventanaFormClosing(object sender, FormClosingEventArgs e)
        {
            try { controlador.detenerAutoplay(); } catch { }

            imgLeon?.Dispose();
            imgGacela?.Dispose();
            imgArbusto?.Dispose();
            imgTierra?.Dispose();

            imgLeon = imgGacela = imgArbusto = imgTierra = null;
        }

        // util: activar double buffering en el panel
        private void activarDoubleBuffer(Control c)
        {
            try
            {
                var prop = typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                if (prop != null) prop.SetValue(c, true, null);
            }
            catch { }
        }

        // Actualiza las etiquetas de estadísticas y habilita/deshabilita botones.
        private void actualizarEstadoUi()
        {
            bool iniciado = controlador.simulacionIniciada;
            bool enAuto = controlador.autoPlay;

            // En modo Auto, solo Pausar está habilitado
            bPausar.Enabled = enAuto;
            bAuto.Enabled = iniciado && !enAuto;
            bPaso.Enabled = iniciado && !enAuto;
            bIniciar.Enabled = !enAuto;
            btnPreparar.Enabled = !enAuto;

            // Actualizar textos de estadísticas
            lTotalLeones.Text = "Total Leones: " + controlador.getTotalLeones();
            lTotalGacelas.Text = "Total Gacelas: " + controlador.getTotalGacelas();
            lTotalPlantas.Text = "Total Plantas: " + controlador.getTotalPlantas();
            int totalSeres = controlador.getTotalLeones() + controlador.getTotalGacelas() + controlador.getTotalPlantas();
            lTotalSeres.Text = "Total Seres: " + totalSeres + " - Pasos: " + controlador.getPasos();
        }

        private void bSalir_Click(object sender, EventArgs e)
        {
            // Preguntar si esta seguro de salir
            var result = MessageBox.Show("¿Estás seguro de que quieres salir?", "Confirmar salida", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnAyuda_Click(object sender, EventArgs e)
        {
            // Mostrar un mensaje con toda la ayuda del juego
            string ayuda = "Safari - Ayuda del Juego\n\n" +
                           "1. Iniciar: Prepara el safari con una configuración por defecto.\n" +
                           "2. Paso: Avanza la simulación un paso manualmente.\n" +
                           "3. Auto: Inicia la simulación automática, avanzando pasos continuamente.\n" +
                           "4. Pausar: Detiene la simulación automática.\n\n" +
                           "Condiciones de Fin:\n" +
                           "- El juego termina cuando no quedan seres vivos (ni animales ni plantas) o cuando el tablero está lleno de plantas.\n" +
                           "- Al finalizar, se mostrará un diálogo para iniciar una nueva partida.";
            MessageBox.Show(ayuda, "Ayuda", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAcercaDe_Click(object sender, EventArgs e)
        {
            // Mostrar un mensaje con información del juego
            string acercaDe = "Safari - Versión 2.0\n\n" +
                              "Desarrollado por Sulaiman Khounsi.\n" +
                              "Este juego simula un ecosistema con leones, gacelas y arbustos.\n\n" +
                              "© 2024 Safari Simulación.";
            MessageBox.Show(acercaDe, "Acerca de Safari", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
