using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic.PowerPacks;
using System.Windows.Forms;
using System.Drawing;


namespace Visual
{
    public class MiFormaContenedor: Control
    {
        private Shape formaSeleccionada;

        private ShapeContainer myShapeContainer;

        public ShapeContainer MyShapeContainer
        {
            get { return myShapeContainer; }
            set { myShapeContainer = value; }
        }



        //funcionalida que se crea de más
        internal Shape FormaSeleccionada
        {
            get { return formaSeleccionada; }
            set {
             
                formaSeleccionada = value; }
        }

        public bool AutoScroll 
        {
            get { return myShapeContainer.AutoScroll; }
            set { myShapeContainer.AutoScroll=value;}

        }
        public virtual void Add(Shape nuevaForma)
        {
            myShapeContainer.Shapes.Add(nuevaForma);
        }

        public virtual void Remove(Shape nuevaForma)
        {
             myShapeContainer.Shapes.Remove(nuevaForma);
        }

        public virtual void RemoveAt(int index)
        {
            myShapeContainer.Shapes.RemoveAt(index);
        }

        public virtual ShapeCollection Shapes
        {
            get {
                return myShapeContainer.Shapes;
            }
        }

        public MiFormaContenedor():base()
        {
            myShapeContainer = new ShapeContainer();
        }


        public new  Point Location 
        {
            get {return myShapeContainer.Location;}
            set { myShapeContainer.Location=value;}
        }
        

         public  new  Padding Margin 
        {
            get {return myShapeContainer.Margin;}
            set { myShapeContainer.Margin=value;}
        }

        public  new string Name
        {
            get { return myShapeContainer.Name; }
            set { myShapeContainer.Name = value; }
        }
            
         
        public  new Size Size 
        {
            get {return myShapeContainer.Size;}
            set { myShapeContainer.Size=value;}
        }


        new event MouseEventHandler MouseClick
        {
            add
            {
                myShapeContainer.MouseClick += value;
            }

            remove
            {
                 
                myShapeContainer.MouseClick -= value;
            }
        }


        public new void Refresh()
        {
            myShapeContainer.Refresh();
        }

        public void Reset()
        {
            myShapeContainer.Shapes.Clear();
            formaSeleccionada = null;
        }

       
     

      
        
        

    }
}
