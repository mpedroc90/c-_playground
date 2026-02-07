using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic.PowerPacks;
using System.Windows.Forms;
using System.Drawing;
using Grafo;


namespace Visual
{
    public class NodoVisual:OvalShape
    {
        

        
        private Label ciudad;
        private Nodo<string> nodo;
        
        private MiFormaContenedor contenedor;

        protected virtual MiFormaContenedor Contenedor
        {
            get { return contenedor; }
            set {
                if (value == null)
                    throw new ArgumentNullException("Debe crear una instancia de contenedor");
                contenedor = value; 
            }
        }

        public Nodo<string> Nodo1
        {
            get { return nodo; }
            set {
                if(value==null)
                    throw new ArgumentNullException("Debe crear una instacia del nodo");
                nodo = value; 
            }
        } 

        public Label Etiqueta
        {
            get { return ciudad;  }
            set {
                if (value == null)
                    throw new ArgumentNullException("Debe crear una instacia de Ciudad");
                ciudad = value; 
            }
        }

        

        public NodoVisual(string ciudad, Point coordenadas,MiFormaContenedor contenedor=null)
        {
           
            //Label
            this.Etiqueta = new Label();
            this.Etiqueta.Text = ciudad;
            this.Etiqueta.Location = new System.Drawing.Point(coordenadas.X + 5, coordenadas.Y + 15);

            //Cambiarle el color al etiqueta del nodo
            this.Etiqueta.BackColor = Color.Red;
            this.Etiqueta.ForeColor = Color.White;
            
            
            this.Etiqueta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            

            

            this.Etiqueta.AutoSize = true;

            this.Etiqueta.DoubleClick += DobleClickNodo;




            //propiedades de nodo
            Contenedor = contenedor;
            BackStyle = BackStyle.Opaque;
            Radio = coordenadas;
            Etiqueta.BackColor = Color.Transparent;
            Size = new System.Drawing.Size(50, 50);
           
            //ponerle color Rojo al ciruclo
            BackColor = Color.Red;


            //cuando se da click se selecciona el nodo
            Click += Click_Nodo;
            Radio = coordenadas;
            Nodo1 = new Nodo<string>(ciudad);
        }


        private void DobleClickNodo(object sender, EventArgs e)
        {
            LabelNodoForm aux = new LabelNodoForm();
            aux.ShowDialog();
            this.ciudad.Text = aux.Label;
        }

        public Point Radio
        {
            get { return Location; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("Debe crear una instacia de Coordenadas");
                Location = value;
            }

        }

        

   
        private void Click_Nodo(object sender, EventArgs e)
        {
            contenedor.FormaSeleccionada = this;
        }


        public override string ToString()
        {
            return Nodo1.Valor + " "+Etiqueta.Text +" "+ Radio.X+" "+Radio.Y;
        }

     }
}
