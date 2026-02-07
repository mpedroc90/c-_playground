using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Collections;

namespace WorkWithList
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ArrayList a = new ArrayList(3);
            a.Insert(0, 10);
          //  MessageBox.Show(((int) a[a.Count-1]).ToString());
            
            

        }

        private void crearListaFijaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ChooseGenerics aux = new ChooseGenerics("fixed","list",this);
            aux.MdiParent = this;
            aux.Show();
        }
    }
}