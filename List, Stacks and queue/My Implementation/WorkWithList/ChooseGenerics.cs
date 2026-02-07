using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WorkWithList
{
    public partial class ChooseGenerics : Form
    {
      
    	private readonly string  type;
        private readonly string  obj;
        private readonly Form1 parents;
        private Form lists;
        public ChooseGenerics(string type , string obj, Form1 parents  )
        {
            this.type = type;
            this.obj  =  obj;
            this.parents = parents;
            
            InitializeComponent();

        }
       

        private void button1_Click(object sender, EventArgs e)
        {


            switch (obj)
            { 
                case "list":
                    if (type=="fixed")
                       { 
                           if (!(amountElementTextBox.Text == string.Empty || amountElementTextBox.Text == "0"))
                           {
                               
                               switch (comboBox1.Text)
                                {
                                    case "Integer":
                                        lists = new FormFixedList<int>(type, comboBox1.Text, int.Parse(amountElementTextBox.Text));
                                        break;
                                    case "Boolean":
                                        lists = new FormFixedList<bool>(type, comboBox1.Text, int.Parse(amountElementTextBox.Text));
                                        break;
                                    case "Char":
                                        lists = new FormFixedList<char>(type, comboBox1.Text, int.Parse(amountElementTextBox.Text));
                                        break;
                                    case "Float":
                                        lists = new FormFixedList<float>(type, comboBox1.Text, int.Parse(amountElementTextBox.Text));
                                        break;
                                    case "Double":
                                        lists = new FormFixedList<double>(type, comboBox1.Text, int.Parse(amountElementTextBox.Text));
                                        break;
                                    case "Object":
                                        lists = new FormFixedList<object>(type, comboBox1.Text, int.Parse(amountElementTextBox.Text));
                                        break;
                                    case "String":
                                        lists = new FormFixedList<string>(type, comboBox1.Text, int.Parse(amountElementTextBox.Text));
                                        break;

                               }
                           }
                           else
                            {
                               switch (comboBox1.Text)
                               {
                                    case "Integer":
                                        lists = new FormFixedList<int>(type, comboBox1.Text);
                                    break;
                                    case "Boolean":
                                        lists = new FormFixedList<bool>(type, comboBox1.Text);
                                    break;
                                    case "Char":
                                        lists = new FormFixedList<char>(type, comboBox1.Text);
                                    break;
                                   
                                    case "Float":
                                        lists = new FormFixedList<float>(type, comboBox1.Text);
                                    break;
                                    
                                    case "Double":
                                        lists = new FormFixedList<double>(type, comboBox1.Text);
                                    break;
                                   
                                     case "Object":
                                         lists = new FormFixedList<object>(type, comboBox1.Text);
                                    break;
                                   
                                       case "String":
                                        lists = new FormFixedList<string>(type, comboBox1.Text);
                                    break;
                                }
                            }
                       }   
                        break;
                    }
                    lists.MdiParent = parents;
                    lists.Show();
               
            
            Close();
            Dispose();
        }

        private void ChooseGenerics_Load(object sender, EventArgs e)
        {
            if (type == "fixed")
            {
                amountElementLabel.Visible = amountElementTextBox.Visible = true;
                Width = 266;
                Height = 141;
                chooseDataTipe.Top = 45;
                chooseDataTipe.Left=12;

            }
        }
    }
}
