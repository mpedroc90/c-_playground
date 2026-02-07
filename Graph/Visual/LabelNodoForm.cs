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
    public partial class LabelNodoForm : Form
    {
        private string label;

        public string Label
        {
            get { return label; }
            set { label = value; }
        }

        public LabelNodoForm()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {

            if (textBox1.Text.Trim() != "")
            {
                label = textBox1.Text;
                Close();
            }
            else
                MessageBox.Show("La etiqueta no debe ser vacia", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
      

        

       
    }
}
