namespace BaezEx2
{
    partial class FrmExam
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnClearCanvas = new System.Windows.Forms.Button();
            this.btnCreateCube = new System.Windows.Forms.Button();
            this.trcZoom = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trcZoom)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(652, 355);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.trcZoom);
            this.groupBox1.Controls.Add(this.btnReturn);
            this.groupBox1.Controls.Add(this.btnClearCanvas);
            this.groupBox1.Controls.Add(this.btnCreateCube);
            this.groupBox1.Location = new System.Drawing.Point(670, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(254, 355);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Panel de Control";
            // 
            // btnReturn
            // 
            this.btnReturn.BackColor = System.Drawing.Color.CadetBlue;
            this.btnReturn.ForeColor = System.Drawing.SystemColors.Control;
            this.btnReturn.Location = new System.Drawing.Point(6, 48);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(242, 23);
            this.btnReturn.TabIndex = 2;
            this.btnReturn.Text = "Deshacer Cambios";
            this.btnReturn.UseVisualStyleBackColor = false;
            // 
            // btnClearCanvas
            // 
            this.btnClearCanvas.BackColor = System.Drawing.Color.IndianRed;
            this.btnClearCanvas.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnClearCanvas.Location = new System.Drawing.Point(6, 19);
            this.btnClearCanvas.Name = "btnClearCanvas";
            this.btnClearCanvas.Size = new System.Drawing.Size(242, 23);
            this.btnClearCanvas.TabIndex = 1;
            this.btnClearCanvas.Text = "Limpiar Canvas";
            this.btnClearCanvas.UseVisualStyleBackColor = false;
            // 
            // btnCreateCube
            // 
            this.btnCreateCube.Location = new System.Drawing.Point(6, 76);
            this.btnCreateCube.Name = "btnCreateCube";
            this.btnCreateCube.Size = new System.Drawing.Size(242, 23);
            this.btnCreateCube.TabIndex = 0;
            this.btnCreateCube.Text = "Crear Cubo";
            this.btnCreateCube.UseVisualStyleBackColor = true;
            // 
            // trcZoom
            // 
            this.trcZoom.Location = new System.Drawing.Point(46, 304);
            this.trcZoom.Name = "trcZoom";
            this.trcZoom.Size = new System.Drawing.Size(202, 45);
            this.trcZoom.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 314);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Zoom";
            // 
            // FrmExam
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(936, 379);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.pictureBox1);
            this.Name = "FrmExam";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Figuras 3D";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trcZoom)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnClearCanvas;
        private System.Windows.Forms.Button btnCreateCube;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TrackBar trcZoom;
    }
}

