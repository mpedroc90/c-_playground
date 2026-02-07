using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {

        private RamdonNumbers rand = new RamdonNumbers();

        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            rand.Clear();
        }


        private void Reset()
        {
            progressBar1.Value = 0;
            label2.Text = "0%";

        }




       


        private void button1_Click(object sender, EventArgs e)
        {
          
            switch (saveFileDialog1.ShowDialog(this))
            {
                case DialogResult.Cancel:
                    break;
                case DialogResult.OK:
                    Reset();

                    

                    button1.Enabled = false;
                    button2.Enabled = false;

                    button3.Enabled = false;
                    button4.Enabled = false;
                    numericUpDown1.Enabled = false;
                    Cursor = Cursors.WaitCursor;

                    panel1.Visible = true;
                    panel1.Refresh();
                    int cant = (int) numericUpDown1.Value;
                    int c = 0;
                    this.Refresh();
                    foreach (var number in rand.GenerateAndSave(cant, saveFileDialog1.FileName, listBox1.Items.Count == 0))
                    {
                        c++;

                        listBox1.Items.Add(number);
                        progressBar1.Value = (int) ((c*100)/(double) cant);
                   
                        label2.Text = progressBar1.Value.ToString() + "%";
                        label2.Refresh();
                        listBox1.Refresh();
                         progressBar1.Refresh();
                        listBox1.SelectedIndex = listBox1.Items.Count - 1;
                    }
                    panel1.Visible = false;
                    Console.Beep();

                    button1.Enabled = true;
                    button2.Enabled = true;
                    button3.Enabled = true;
                    button4.Enabled = true;
                    numericUpDown1.Enabled = true;
                    Cursor = Cursors.Default;
                    break;

            }

          






        }

        private void button3_Click(object sender, EventArgs e)
        {
            switch (saveFileDialog1.ShowDialog(this))
            {
                case DialogResult.Cancel:
                    break;
                case DialogResult.OK:

                    
                    button1.Enabled = false;
                    button2.Enabled = false;

                    button3.Enabled = false;
                    button4.Enabled = false;
                    numericUpDown1.Enabled = false;
                    Cursor = Cursors.WaitCursor;
                    Reset();
                    this.Refresh();
                    panel1.Visible = true;
                    panel1.Refresh();
                    int cant = listBox1.Items.Count;
                    int c = 0;
                    foreach (var number in rand.Save(saveFileDialog1.FileName))
                    {
                        c++;
                        progressBar1.Value = (int)(c*100 / (double)cant) ;
                        label2.Text = progressBar1.Value.ToString() + "%";
                        label2.Refresh();
                        progressBar1.Refresh();
                    }
                     panel1.Visible = false;
                    Console.Beep();
        

                      button1.Enabled = true;
                    button2.Enabled = true;
                    button3.Enabled = true;
                    button4.Enabled = true;
                    numericUpDown1.Enabled = true;
                    Cursor = Cursors.Default;

                    break;

            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(rand.NextNumber);
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void acercaDeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new AboutBox1().ShowDialog(this);
        }
    }
}
