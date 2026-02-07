using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Visual
{
    public partial class LabelAristaForm : Form
    {
        private double label;

        public double Label
        {
            get { return label; }
            set { label = value; }
        }
        public LabelAristaForm()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            Label = (double)numericUpDown1.Value;
            Close();
        }
    }
}
