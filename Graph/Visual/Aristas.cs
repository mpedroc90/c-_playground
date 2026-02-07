using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic.PowerPacks;
using Grafo;
using System.Windows.Forms;
using System.Drawing;



//poner una sola arista 
//volver a pintar.
namespace Visual
{
    class Aristas:LineShape
    {
     
        public Arista<string> Arista1
        {
            get;
            set;
        }

        public Arista<string> Arista2 { get; set; }
        private Label label;

        private double Cost 
        {
            get { return Arista1.Costo; }

            set{
                Arista1.Costo = value;
                Arista2.Costo = value;
                Label.Text = value.ToString("0.00");
            }
        }


        public Label Label
        {
            get {
                return label; 
            }
            set { 
                label = value; 
            }
        }
        MiFormaContenedor contenedor;

        public MiFormaContenedor Contenedor
        {
            get { return contenedor; }
            set { contenedor = value; }
        }

        public Aristas(NodoVisual primerNodo, NodoVisual segundoNodo,MiFormaContenedor contenedor,double costo=1)
        {


            Contenedor = contenedor;
            Label = new Label();
            Label.Text = costo.ToString("0.00");
            Label.Location=new Point((primerNodo.Radio.X+segundoNodo.Radio.X)/2,(primerNodo.Radio.Y+segundoNodo.Radio.Y)/2);
            
           
            X1 = primerNodo.Radio.X + 25;
            Y1 = primerNodo.Radio.Y + 25;
            X2 = segundoNodo.Radio.X + 25;
            Y2 = segundoNodo.Radio.Y + 25;

            Arista1 = new Arista<string>(primerNodo.Nodo1, segundoNodo.Nodo1, costo);
            Arista2 = new Arista<string>(segundoNodo.Nodo1, primerNodo.Nodo1, costo);


            Label.DoubleClick += Aristas_DoubleClick;
            this.DoubleClick+=Aristas_DoubleClick;
            this.Click+=Aristas_Click;
            label.Click += Aristas_Click;
         
        }

        
        private void Aristas_Click(object sender, EventArgs e)
        {
                contenedor.FormaSeleccionada = this;
        }

        private void Aristas_DoubleClick(object sender, EventArgs e)
        {
                 LabelAristaForm aux = new LabelAristaForm();
                 aux.ShowDialog();
                 Cost = aux.Label;
        }

        public override string ToString()
        {
            return Arista1.ToString();
        }




      
    }
}
