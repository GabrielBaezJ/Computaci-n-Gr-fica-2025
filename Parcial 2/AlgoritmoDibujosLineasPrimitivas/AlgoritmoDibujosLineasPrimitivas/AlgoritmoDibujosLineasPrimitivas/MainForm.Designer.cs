namespace AlgoritmoDibujosLineasPrimitivas
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // ========================================
        // Declaración de controles
        // ========================================

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox gbpConfiguracion;
        private System.Windows.Forms.Label lblX1;
        private System.Windows.Forms.TextBox txtX1;
        private System.Windows.Forms.Label lblY1;
        private System.Windows.Forms.TextBox txtY1;
        private System.Windows.Forms.Label lblX2;
        private System.Windows.Forms.TextBox txtX2;
        private System.Windows.Forms.Label lblY2;
        private System.Windows.Forms.TextBox txtY2;
        private System.Windows.Forms.Label lblAlgoritmo;
        private System.Windows.Forms.ComboBox cmbAlgoritmo;
        private System.Windows.Forms.Button btnGraficar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.PictureBox pictureBoxCanvas;
        private System.Windows.Forms.GroupBox gbpVisualizacion;
        private System.Windows.Forms.Panel pnlControles;
        private System.Windows.Forms.Panel pnlPrincipal;

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlPrincipal = new System.Windows.Forms.Panel();
            this.pnlControles = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.gbpConfiguracion = new System.Windows.Forms.GroupBox();
            this.lblX1 = new System.Windows.Forms.Label();
            this.txtX1 = new System.Windows.Forms.TextBox();
            this.lblY1 = new System.Windows.Forms.Label();
            this.txtY1 = new System.Windows.Forms.TextBox();
            this.lblX2 = new System.Windows.Forms.Label();
            this.txtX2 = new System.Windows.Forms.TextBox();
            this.lblY2 = new System.Windows.Forms.Label();
            this.txtY2 = new System.Windows.Forms.TextBox();
            this.lblAlgoritmo = new System.Windows.Forms.Label();
            this.cmbAlgoritmo = new System.Windows.Forms.ComboBox();
            this.btnGraficar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblEstado = new System.Windows.Forms.Label();
            this.gbpVisualizacion = new System.Windows.Forms.GroupBox();
            this.pictureBoxCanvas = new System.Windows.Forms.PictureBox();
            
            this.pnlPrincipal.SuspendLayout();
            this.pnlControles.SuspendLayout();
            this.gbpConfiguracion.SuspendLayout();
            this.gbpVisualizacion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCanvas)).BeginInit();
            this.SuspendLayout();

            // ========================================
            // pnlPrincipal - Panel Principal
            // ========================================
            this.pnlPrincipal.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);
            this.pnlPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPrincipal.Controls.Add(this.gbpVisualizacion);
            this.pnlPrincipal.Controls.Add(this.pnlControles);
            this.pnlPrincipal.Location = new System.Drawing.Point(0, 0);
            this.pnlPrincipal.Name = "pnlPrincipal";
            this.pnlPrincipal.Padding = new System.Windows.Forms.Padding(15);
            this.pnlPrincipal.Size = new System.Drawing.Size(1400, 750);
            this.pnlPrincipal.TabIndex = 0;

            // ========================================
            // pnlControles - Panel de Controles (izquierda)
            // ========================================
            this.pnlControles.BackColor = System.Drawing.Color.White;
            this.pnlControles.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlControles.Width = 320;
            this.pnlControles.Padding = new System.Windows.Forms.Padding(20);
            this.pnlControles.Controls.Add(this.lblEstado);
            this.pnlControles.Controls.Add(this.btnLimpiar);
            this.pnlControles.Controls.Add(this.btnGraficar);
            this.pnlControles.Controls.Add(this.cmbAlgoritmo);
            this.pnlControles.Controls.Add(this.lblAlgoritmo);
            this.pnlControles.Controls.Add(this.gbpConfiguracion);
            this.pnlControles.Controls.Add(this.lblSubtitulo);
            this.pnlControles.Controls.Add(this.lblTitulo);
            this.pnlControles.TabIndex = 0;

            // ========================================
            // lblTitulo
            // ========================================
            this.lblTitulo.AutoSize = false;
            this.lblTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.lblTitulo.Text = "Rasterización de Líneas";
            this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitulo.Height = 50;

            // ========================================
            // lblSubtitulo
            // ========================================
            this.lblSubtitulo.AutoSize = false;
            this.lblSubtitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSubtitulo.Text = "Visualiza los algoritmos DDA, Bresenham y Punto Medio";
            this.lblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblSubtitulo.Height = 25;

            // ========================================
            // gbpConfiguracion - GroupBox de Configuración
            // ========================================
            this.gbpConfiguracion.AutoSize = false;
            this.gbpConfiguracion.Controls.Add(this.cmbAlgoritmo);
            this.gbpConfiguracion.Controls.Add(this.lblAlgoritmo);
            this.gbpConfiguracion.Controls.Add(this.txtY2);
            this.gbpConfiguracion.Controls.Add(this.lblY2);
            this.gbpConfiguracion.Controls.Add(this.txtX2);
            this.gbpConfiguracion.Controls.Add(this.lblX2);
            this.gbpConfiguracion.Controls.Add(this.txtY1);
            this.gbpConfiguracion.Controls.Add(this.lblY1);
            this.gbpConfiguracion.Controls.Add(this.txtX1);
            this.gbpConfiguracion.Controls.Add(this.lblX1);
            this.gbpConfiguracion.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbpConfiguracion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbpConfiguracion.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.gbpConfiguracion.Location = new System.Drawing.Point(0, 75);
            this.gbpConfiguracion.Name = "gbpConfiguracion";
            this.gbpConfiguracion.Padding = new System.Windows.Forms.Padding(15);
            this.gbpConfiguracion.Size = new System.Drawing.Size(280, 330);
            this.gbpConfiguracion.TabIndex = 1;
            this.gbpConfiguracion.TabStop = false;
            this.gbpConfiguracion.Text = "Configuración";

            // ========================================
            // lblX1
            // ========================================
            this.lblX1.AutoSize = true;
            this.lblX1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblX1.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblX1.Location = new System.Drawing.Point(15, 25);
            this.lblX1.Name = "lblX1";
            this.lblX1.Size = new System.Drawing.Size(70, 15);
            this.lblX1.TabIndex = 0;
            this.lblX1.Text = "X? (Inicio):";

            // ========================================
            // txtX1
            // ========================================
            this.txtX1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtX1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtX1.Location = new System.Drawing.Point(15, 45);
            this.txtX1.Name = "txtX1";
            this.txtX1.Size = new System.Drawing.Size(250, 25);
            this.txtX1.TabIndex = 1;

            // ========================================
            // lblY1
            // ========================================
            this.lblY1.AutoSize = true;
            this.lblY1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblY1.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblY1.Location = new System.Drawing.Point(15, 75);
            this.lblY1.Name = "lblY1";
            this.lblY1.Size = new System.Drawing.Size(70, 15);
            this.lblY1.TabIndex = 2;
            this.lblY1.Text = "Y? (Inicio):";

            // ========================================
            // txtY1
            // ========================================
            this.txtY1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtY1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtY1.Location = new System.Drawing.Point(15, 95);
            this.txtY1.Name = "txtY1";
            this.txtY1.Size = new System.Drawing.Size(250, 25);
            this.txtY1.TabIndex = 3;

            // ========================================
            // lblX2
            // ========================================
            this.lblX2.AutoSize = true;
            this.lblX2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblX2.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblX2.Location = new System.Drawing.Point(15, 125);
            this.lblX2.Name = "lblX2";
            this.lblX2.Size = new System.Drawing.Size(70, 15);
            this.lblX2.TabIndex = 4;
            this.lblX2.Text = "X? (Final):";

            // ========================================
            // txtX2
            // ========================================
            this.txtX2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtX2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtX2.Location = new System.Drawing.Point(15, 145);
            this.txtX2.Name = "txtX2";
            this.txtX2.Size = new System.Drawing.Size(250, 25);
            this.txtX2.TabIndex = 5;

            // ========================================
            // lblY2
            // ========================================
            this.lblY2.AutoSize = true;
            this.lblY2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblY2.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblY2.Location = new System.Drawing.Point(15, 175);
            this.lblY2.Name = "lblY2";
            this.lblY2.Size = new System.Drawing.Size(70, 15);
            this.lblY2.TabIndex = 6;
            this.lblY2.Text = "Y? (Final):";

            // ========================================
            // txtY2
            // ========================================
            this.txtY2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtY2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtY2.Location = new System.Drawing.Point(15, 195);
            this.txtY2.Name = "txtY2";
            this.txtY2.Size = new System.Drawing.Size(250, 25);
            this.txtY2.TabIndex = 7;

            // ========================================
            // lblAlgoritmo
            // ========================================
            this.lblAlgoritmo.AutoSize = true;
            this.lblAlgoritmo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAlgoritmo.ForeColor = System.Drawing.Color.FromArgb(80, 80, 80);
            this.lblAlgoritmo.Location = new System.Drawing.Point(15, 225);
            this.lblAlgoritmo.Name = "lblAlgoritmo";
            this.lblAlgoritmo.Size = new System.Drawing.Size(100, 15);
            this.lblAlgoritmo.TabIndex = 8;
            this.lblAlgoritmo.Text = "Algoritmo:";

            // ========================================
            // cmbAlgoritmo
            // ========================================
            this.cmbAlgoritmo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAlgoritmo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbAlgoritmo.FormattingEnabled = true;
            this.cmbAlgoritmo.Location = new System.Drawing.Point(15, 245);
            this.cmbAlgoritmo.Name = "cmbAlgoritmo";
            this.cmbAlgoritmo.Size = new System.Drawing.Size(250, 25);
            this.cmbAlgoritmo.TabIndex = 9;

            // ========================================
            // btnGraficar
            // ========================================
            this.btnGraficar.BackColor = System.Drawing.Color.FromArgb(102, 126, 234);
            this.btnGraficar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnGraficar.FlatAppearance.BorderSize = 0;
            this.btnGraficar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGraficar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnGraficar.ForeColor = System.Drawing.Color.White;
            this.btnGraficar.Height = 45;
            this.btnGraficar.Location = new System.Drawing.Point(0, 405);
            this.btnGraficar.Margin = new System.Windows.Forms.Padding(0, 10, 0, 5);
            this.btnGraficar.Name = "btnGraficar";
            this.btnGraficar.Size = new System.Drawing.Size(280, 45);
            this.btnGraficar.TabIndex = 10;
            this.btnGraficar.Text = "? GRAFICAR LÍNEA";
            this.btnGraficar.UseVisualStyleBackColor = false;
            this.btnGraficar.Click += new System.EventHandler(this.btnGraficar_Click);

            // ========================================
            // btnLimpiar
            // ========================================
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(200, 200, 200);
            this.btnLimpiar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnLimpiar.FlatAppearance.BorderSize = 0;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Height = 40;
            this.btnLimpiar.Location = new System.Drawing.Point(0, 450);
            this.btnLimpiar.Margin = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(280, 40);
            this.btnLimpiar.TabIndex = 11;
            this.btnLimpiar.Text = "?? LIMPIAR CANVAS";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);

            // ========================================
            // lblEstado
            // ========================================
            this.lblEstado.AutoSize = false;
            this.lblEstado.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEstado.ForeColor = System.Drawing.Color.Gray;
            this.lblEstado.Location = new System.Drawing.Point(0, 490);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Padding = new System.Windows.Forms.Padding(20, 10, 20, 10);
            this.lblEstado.Size = new System.Drawing.Size(280, 40);
            this.lblEstado.TabIndex = 12;
            this.lblEstado.Text = "Estado: Esperando entrada";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.TopCenter;

            // ========================================
            // gbpVisualizacion - GroupBox de Visualización
            // ========================================
            this.gbpVisualizacion.AutoSize = false;
            this.gbpVisualizacion.Controls.Add(this.pictureBoxCanvas);
            this.gbpVisualizacion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbpVisualizacion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.gbpVisualizacion.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.gbpVisualizacion.Location = new System.Drawing.Point(350, 15);
            this.gbpVisualizacion.Name = "gbpVisualizacion";
            this.gbpVisualizacion.Padding = new System.Windows.Forms.Padding(15);
            this.gbpVisualizacion.Size = new System.Drawing.Size(1035, 720);
            this.gbpVisualizacion.TabIndex = 1;
            this.gbpVisualizacion.TabStop = false;
            this.gbpVisualizacion.Text = "Área de Visualización";

            // ========================================
            // pictureBoxCanvas
            // ========================================
            this.pictureBoxCanvas.BackColor = System.Drawing.Color.White;
            this.pictureBoxCanvas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxCanvas.Location = new System.Drawing.Point(15, 28);
            this.pictureBoxCanvas.Name = "pictureBoxCanvas";
            this.pictureBoxCanvas.Size = new System.Drawing.Size(1005, 677);
            this.pictureBoxCanvas.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxCanvas.TabIndex = 0;
            this.pictureBoxCanvas.TabStop = false;

            // ========================================
            // MainForm
            // ========================================
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1400, 750);
            this.Controls.Add(this.pnlPrincipal);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1400, 750);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rasterización de Líneas - Algoritmos DDA, Bresenham y Punto Medio";
            this.pnlPrincipal.ResumeLayout(false);
            this.pnlControles.ResumeLayout(false);
            this.gbpConfiguracion.ResumeLayout(false);
            this.gbpConfiguracion.PerformLayout();
            this.gbpVisualizacion.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxCanvas)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
