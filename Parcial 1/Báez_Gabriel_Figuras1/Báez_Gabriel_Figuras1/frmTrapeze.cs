using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Báez_Gabriel_Figuras1
{
    public partial class frmTrapeze : Form
    {
        private CTrapecio ObjTrapecio = new CTrapecio();

        public frmTrapeze()
        {
            InitializeComponent();
        }

        private void frmTrapeze_Load(object sender, EventArgs e)
        {
            ObjTrapecio.InitializeData(txtHeight, txtBaseMayor, txtMinorBase, txtSide, txtPerimeter, txtArea);
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            ObjTrapecio.ReadData(txtHeight, txtBaseMayor, txtMinorBase, txtSide);
            ObjTrapecio.PerimeterTrapecio();
            ObjTrapecio.AreaTrapecio();
            ObjTrapecio.PrintData(txtPerimeter, txtArea);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ObjTrapecio.InitializeData(txtHeight, txtBaseMayor, txtMinorBase, txtSide, txtPerimeter, txtArea);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            ObjTrapecio.CloseForm(this);
        }
    }
}
