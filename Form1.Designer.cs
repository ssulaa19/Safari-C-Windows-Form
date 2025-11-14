namespace Safari
{
    partial class VentanaP
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnPreparar = new System.Windows.Forms.Button();
            this.topPanel = new System.Windows.Forms.Panel();
            this.btnAcercaDe = new System.Windows.Forms.Button();
            this.btnAyuda = new System.Windows.Forms.Button();
            this.tlpGrupos = new System.Windows.Forms.TableLayoutPanel();
            this.gbOpciones = new System.Windows.Forms.GroupBox();
            this.bPausar = new System.Windows.Forms.Button();
            this.bAuto = new System.Windows.Forms.Button();
            this.bPaso = new System.Windows.Forms.Button();
            this.bIniciar = new System.Windows.Forms.Button();
            this.gbStats = new System.Windows.Forms.GroupBox();
            this.lTotalLeones = new System.Windows.Forms.Label();
            this.lTotalGacelas = new System.Windows.Forms.Label();
            this.lTotalPlantas = new System.Windows.Forms.Label();
            this.lTotalSeres = new System.Windows.Forms.Label();
            this.panelSafari = new System.Windows.Forms.Panel();
            this.bSalir = new System.Windows.Forms.Button();
            this.topPanel.SuspendLayout();
            this.tlpGrupos.SuspendLayout();
            this.gbOpciones.SuspendLayout();
            this.gbStats.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnPreparar
            // 
            this.btnPreparar.Location = new System.Drawing.Point(720, 10);
            this.btnPreparar.Name = "btnPreparar";
            this.btnPreparar.Size = new System.Drawing.Size(112, 23);
            this.btnPreparar.TabIndex = 0;
            this.btnPreparar.Text = "Iniciar | Reiniciar";
            this.btnPreparar.UseVisualStyleBackColor = true;
            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.SystemColors.Info;
            this.topPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.topPanel.Controls.Add(this.btnAcercaDe);
            this.topPanel.Controls.Add(this.btnAyuda);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Name = "topPanel";
            this.topPanel.Size = new System.Drawing.Size(1015, 27);
            this.topPanel.TabIndex = 1;
            // 
            // btnAcercaDe
            // 
            this.btnAcercaDe.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnAcercaDe.Location = new System.Drawing.Point(75, 0);
            this.btnAcercaDe.Name = "btnAcercaDe";
            this.btnAcercaDe.Size = new System.Drawing.Size(84, 25);
            this.btnAcercaDe.TabIndex = 1;
            this.btnAcercaDe.Text = "Acerca De";
            this.btnAcercaDe.UseVisualStyleBackColor = true;
            this.btnAcercaDe.Click += new System.EventHandler(this.btnAcercaDe_Click);
            // 
            // btnAyuda
            // 
            this.btnAyuda.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnAyuda.Location = new System.Drawing.Point(0, 0);
            this.btnAyuda.Name = "btnAyuda";
            this.btnAyuda.Size = new System.Drawing.Size(75, 25);
            this.btnAyuda.TabIndex = 0;
            this.btnAyuda.Text = "Ayuda";
            this.btnAyuda.UseVisualStyleBackColor = true;
            this.btnAyuda.Click += new System.EventHandler(this.btnAyuda_Click);
            // 
            // tlpGrupos
            // 
            this.tlpGrupos.BackColor = System.Drawing.Color.LightSteelBlue;
            this.tlpGrupos.ColumnCount = 2;
            this.tlpGrupos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpGrupos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpGrupos.Controls.Add(this.gbOpciones, 0, 0);
            this.tlpGrupos.Controls.Add(this.gbStats, 1, 0);
            this.tlpGrupos.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpGrupos.Location = new System.Drawing.Point(0, 27);
            this.tlpGrupos.Name = "tlpGrupos";
            this.tlpGrupos.RowCount = 1;
            this.tlpGrupos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpGrupos.Size = new System.Drawing.Size(1015, 50);
            this.tlpGrupos.TabIndex = 2;
            // 
            // gbOpciones
            // 
            this.gbOpciones.Controls.Add(this.bSalir);
            this.gbOpciones.Controls.Add(this.bPausar);
            this.gbOpciones.Controls.Add(this.bAuto);
            this.gbOpciones.Controls.Add(this.bPaso);
            this.gbOpciones.Controls.Add(this.bIniciar);
            this.gbOpciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbOpciones.Location = new System.Drawing.Point(3, 3);
            this.gbOpciones.Name = "gbOpciones";
            this.gbOpciones.Size = new System.Drawing.Size(450, 44);
            this.gbOpciones.TabIndex = 0;
            this.gbOpciones.TabStop = false;
            this.gbOpciones.Text = "Opciones";
            // 
            // bPausar
            // 
            this.bPausar.Dock = System.Windows.Forms.DockStyle.Left;
            this.bPausar.Location = new System.Drawing.Point(222, 18);
            this.bPausar.Name = "bPausar";
            this.bPausar.Size = new System.Drawing.Size(75, 23);
            this.bPausar.TabIndex = 3;
            this.bPausar.Text = "Pausar";
            this.bPausar.UseVisualStyleBackColor = true;
            // 
            // bAuto
            // 
            this.bAuto.Dock = System.Windows.Forms.DockStyle.Left;
            this.bAuto.Location = new System.Drawing.Point(147, 18);
            this.bAuto.Name = "bAuto";
            this.bAuto.Size = new System.Drawing.Size(75, 23);
            this.bAuto.TabIndex = 2;
            this.bAuto.Text = "Auto";
            this.bAuto.UseVisualStyleBackColor = true;
            // 
            // bPaso
            // 
            this.bPaso.Dock = System.Windows.Forms.DockStyle.Left;
            this.bPaso.Location = new System.Drawing.Point(73, 18);
            this.bPaso.Name = "bPaso";
            this.bPaso.Size = new System.Drawing.Size(74, 23);
            this.bPaso.TabIndex = 1;
            this.bPaso.Text = "Paso";
            this.bPaso.UseVisualStyleBackColor = true;
            // 
            // bIniciar
            // 
            this.bIniciar.Dock = System.Windows.Forms.DockStyle.Left;
            this.bIniciar.Location = new System.Drawing.Point(3, 18);
            this.bIniciar.Name = "bIniciar";
            this.bIniciar.Size = new System.Drawing.Size(70, 23);
            this.bIniciar.TabIndex = 0;
            this.bIniciar.Text = "Iniciar";
            this.bIniciar.UseVisualStyleBackColor = true;
            // 
            // gbStats
            // 
            this.gbStats.Controls.Add(this.lTotalLeones);
            this.gbStats.Controls.Add(this.lTotalGacelas);
            this.gbStats.Controls.Add(this.lTotalPlantas);
            this.gbStats.Controls.Add(this.lTotalSeres);
            this.gbStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbStats.Location = new System.Drawing.Point(459, 3);
            this.gbStats.Name = "gbStats";
            this.gbStats.Size = new System.Drawing.Size(553, 44);
            this.gbStats.TabIndex = 1;
            this.gbStats.TabStop = false;
            this.gbStats.Text = "Estadísticas";
            // 
            // lTotalLeones
            // 
            this.lTotalLeones.AutoSize = true;
            this.lTotalLeones.Dock = System.Windows.Forms.DockStyle.Left;
            this.lTotalLeones.Location = new System.Drawing.Point(276, 18);
            this.lTotalLeones.Name = "lTotalLeones";
            this.lTotalLeones.Size = new System.Drawing.Size(92, 16);
            this.lTotalLeones.TabIndex = 3;
            this.lTotalLeones.Text = "Total Leones: ";
            // 
            // lTotalGacelas
            // 
            this.lTotalGacelas.AutoSize = true;
            this.lTotalGacelas.Dock = System.Windows.Forms.DockStyle.Left;
            this.lTotalGacelas.Location = new System.Drawing.Point(178, 18);
            this.lTotalGacelas.Name = "lTotalGacelas";
            this.lTotalGacelas.Size = new System.Drawing.Size(98, 16);
            this.lTotalGacelas.TabIndex = 2;
            this.lTotalGacelas.Text = "Total Gacelas: ";
            // 
            // lTotalPlantas
            // 
            this.lTotalPlantas.AutoSize = true;
            this.lTotalPlantas.Dock = System.Windows.Forms.DockStyle.Left;
            this.lTotalPlantas.Location = new System.Drawing.Point(86, 18);
            this.lTotalPlantas.Name = "lTotalPlantas";
            this.lTotalPlantas.Size = new System.Drawing.Size(92, 16);
            this.lTotalPlantas.TabIndex = 1;
            this.lTotalPlantas.Text = "Total Plantas: ";
            // 
            // lTotalSeres
            // 
            this.lTotalSeres.AutoSize = true;
            this.lTotalSeres.Dock = System.Windows.Forms.DockStyle.Left;
            this.lTotalSeres.Location = new System.Drawing.Point(3, 18);
            this.lTotalSeres.Name = "lTotalSeres";
            this.lTotalSeres.Size = new System.Drawing.Size(83, 16);
            this.lTotalSeres.TabIndex = 0;
            this.lTotalSeres.Text = "Total Seres: ";
            this.lTotalSeres.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelSafari
            // 
            this.panelSafari.BackColor = System.Drawing.Color.MintCream;
            this.panelSafari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSafari.Location = new System.Drawing.Point(0, 77);
            this.panelSafari.Name = "panelSafari";
            this.panelSafari.Size = new System.Drawing.Size(1015, 326);
            this.panelSafari.TabIndex = 3;
            this.panelSafari.Paint += new System.Windows.Forms.PaintEventHandler(this.panelSafari_Paint);
            // 
            // bSalir
            // 
            this.bSalir.Dock = System.Windows.Forms.DockStyle.Left;
            this.bSalir.Location = new System.Drawing.Point(297, 18);
            this.bSalir.Name = "bSalir";
            this.bSalir.Size = new System.Drawing.Size(75, 23);
            this.bSalir.TabIndex = 4;
            this.bSalir.Text = "Salir";
            this.bSalir.UseVisualStyleBackColor = true;
            this.bSalir.Click += new System.EventHandler(this.bSalir_Click);
            // 
            // VentanaP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1015, 403);
            this.Controls.Add(this.panelSafari);
            this.Controls.Add(this.tlpGrupos);
            this.Controls.Add(this.topPanel);
            this.Controls.Add(this.btnPreparar);
            this.Location = new System.Drawing.Point(10, 10);
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "VentanaP";
            this.Text = "Safari";
            this.Load += new System.EventHandler(this.VentanaP_Load);
            this.topPanel.ResumeLayout(false);
            this.tlpGrupos.ResumeLayout(false);
            this.gbOpciones.ResumeLayout(false);
            this.gbStats.ResumeLayout(false);
            this.gbStats.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnPreparar;
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Button btnAyuda;
        private System.Windows.Forms.Button btnAcercaDe;
        private System.Windows.Forms.TableLayoutPanel tlpGrupos;
        private System.Windows.Forms.GroupBox gbOpciones;
        private System.Windows.Forms.Button bIniciar;
        private System.Windows.Forms.Button bAuto;
        private System.Windows.Forms.Button bPaso;
        private System.Windows.Forms.Button bPausar;
        private System.Windows.Forms.GroupBox gbStats;
        private System.Windows.Forms.Label lTotalPlantas;
        private System.Windows.Forms.Label lTotalSeres;
        private System.Windows.Forms.Label lTotalGacelas;
        private System.Windows.Forms.Label lTotalLeones;
        private System.Windows.Forms.Panel panelSafari;
        private System.Windows.Forms.Button bSalir;
    }
}

