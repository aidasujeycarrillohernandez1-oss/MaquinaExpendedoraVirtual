using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MaquinaExpendedoraVirtual
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }
        private void maquinaExpendedoraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MaquinaVirtual frm = new MaquinaVirtual();

            frm.MdiParent = this;

            frm.Show();
        }

        
        private void CargaFormulario(Form formulario)
        {
            if (formulario != null)
            {
                if (formulario.WindowState == FormWindowState.Minimized)
                    formulario.WindowState = FormWindowState.Normal;
                else
                    formulario.Activate();
            }
            else
            {
                formulario = new MaquinaVirtual();
                formulario.MdiParent = this;
                formulario.FormClosed += (sen, eventargs) => formulario.Dispose();
                formulario.Show();
            }
        }
    }
}
