using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace n_Reinas
{
    public partial class FPrincipal : Form
    {
        public FPrincipal()
        {
            InitializeComponent();
        }

        private void verTableroToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FChessBoard f = new FChessBoard(this);
            f.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
          
        }

        private void Presentacion_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = (MessageBox.Show("¿Desea salir?", "Cerrar Proyecto", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes);
        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FAcercaDe f = new FAcercaDe();
            f.ShowDialog(this);
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

       

    }
}
