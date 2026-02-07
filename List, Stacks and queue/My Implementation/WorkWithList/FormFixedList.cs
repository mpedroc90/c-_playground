using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MyList;

namespace WorkWithList
{
    public partial class FormFixedList<T> : Form
    {
       private MyList<T> List;
       private string dataType;
       
       
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataType"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private T Casting(string dataType, string value)
        {
           
                                        
                switch (dataType)
                { 
                    case "Integer":
                         return (T)(object)int.Parse(value);
                 
                    case "Float":
                        return (T)(object)float.Parse(value);
                    
                    
                    case "Double":
                        return (T)(object)double.Parse(value);
                   
                    
                    case "Boolean":
                        return (T)(object)bool.Parse(value);
                   

                    default :
                        return (T)(object)value;
                    
                 }
                          
             
           
                
          
  }
       
        
        
        
        public FormFixedList(string type, string dataType, int amount)
        {
           
            List = (amount>0)? new MyFixedList<T>(amount) : new MyFixedList<T>();
            this.dataType = dataType;
            InitializeComponent();
        }
        public FormFixedList(string type, string dataType)
        {
            switch (type)
            {
                case "fixed":
                //    List = new MyFixedList<T>(amount);
                break;

            }
            this.dataType = dataType;
            InitializeComponent();
        }

        private void adicionar_Click(object sender, EventArgs e)
        {
            try
            {
                T item = Casting(dataType, addTextBox1.Text);
                List.Add(item);
                label1.Text=List.Count.ToString();
                richTextBox1.AppendText( "Se ha agregado el valor " + addTextBox1.Text+"\n");
            }
            catch (InvalidCastException)
            {
                MessageBox.Show("Inserte un valor del tipo de dato", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Inserte un valor del tipo de dato", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           catch (Exception errors)
            {
                MessageBox.Show(errors.Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void insertarButton_Click(object sender, EventArgs e)
        {
            try
            {
                List.Insert(int.Parse(insertNumericUpDown.Text),Casting(dataType,addTextBox1.Text));
                richTextBox1.AppendText("Se ha insertado el valor " + addTextBox1.Text + "en la posicion "+insertNumericUpDown.Text+"\n");
                label1.Text=List.Count.ToString();
            }
            catch (InvalidCastException)
            {
                MessageBox.Show("Inserte un valor del tipo de dato", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Inserte un valor del tipo de dato", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception errors)
            {
                MessageBox.Show(errors.Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
        
      
        
        void removeClick(object sender, EventArgs e)
        {
        	try
            {
                T item = Casting(dataType, addTextBox1.Text);
                List.Remove(item);
                label1.Text=List.Count.ToString();
                richTextBox1.AppendText( "Se ha eliminado el valor " + removeTextBox.Text+"\n");
            }
            catch (InvalidCastException)
            {
                MessageBox.Show("Inserte un valor del tipo de dato", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException)
            {
                MessageBox.Show("Inserte un valor del tipo de dato", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           catch (Exception errors)
            {
                MessageBox.Show(errors.Message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        	
        }
        
        void Label1Click(object sender, EventArgs e)
        {
        	
        }
    }
}
