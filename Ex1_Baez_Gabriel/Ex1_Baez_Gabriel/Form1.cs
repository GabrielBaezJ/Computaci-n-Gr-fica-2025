using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ex1_Baez_Gabriel
{
    public partial class frmSolarSystem2D : Form
    {
        private CSolarSystem solarSystem;
        private PointF centerPoint;
        private int frameCount = 0;

        public frmSolarSystem2D()
        {
            InitializeComponent();
            InitializeSolarSystem();
            SetupEventHandlers();
        }

        private void InitializeSolarSystem()
        {
            centerPoint = new PointF(pnlCanvas.Width / 2f, pnlCanvas.Height / 2f);
            solarSystem = new CSolarSystem(centerPoint);
        }

        private void SetupEventHandlers()
        {
            this.Load += (s, e) =>
            {
                centerPoint = new PointF(pnlCanvas.Width / 2f, pnlCanvas.Height / 2f);
                if (solarSystem != null)
                {
                    solarSystem.Sun.Position = centerPoint;
                }
            };

            pnlCanvas.Resize += (s, e) =>
            {
                centerPoint = new PointF(pnlCanvas.Width / 2f, pnlCanvas.Height / 2f);
                if (solarSystem != null)
                {
                    solarSystem.Sun.Position = centerPoint;
                }
                pnlCanvas.Invalidate();
            };
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            solarSystem.StartAnimation();
            timer1.Start();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            solarSystem.PauseAnimation();
            timer1.Stop();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            solarSystem.ResetAnimation();
            frameCount = 0;
            timer1.Stop();
            pnlCanvas.Invalidate();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            frameCount++;
            solarSystem.UpdateAnimation();
            
            if (frameCount % 10 == 0)
            {
                txtInfo.Text = solarSystem.GetSystemInfo();
            }

            pnlCanvas.Invalidate();
        }

        private void pnlCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (solarSystem != null)
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                solarSystem.DrawSystem(e.Graphics, centerPoint);

                Font font = new Font("Arial", 10, FontStyle.Bold);
                e.Graphics.DrawString($"Fotograma: {frameCount}", font, Brushes.White, 10, 10);
                font.Dispose();
            }
        }
    }
}
