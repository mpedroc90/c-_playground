using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Grafo;
using Grafo.Algoritmo;
using System.Windows.Forms;
using System.Drawing;
using System.IO;



namespace Visual
{
   public class Mapa
    {
        Grafo<string> grafo;

        public Grafo<string> Grafo
        {
            get { return grafo; }
        }
        MiFormaContenedor contenedor;

        public MiFormaContenedor Contenedor
        {
            get { return contenedor; }
            set { contenedor = value; }
        }
        Panel panel;

        public Panel Panel
        {
            get { return panel; }
            set { panel = value; }
        }
        InsertarArista insertarAristaAcccion;

        public bool AlgunCambio
        {
            get;
            set;
        }


        int cantNodos = 0;
        public Mapa(MiFormaContenedor contenedor,Panel panel)
        {
            
            Contenedor = contenedor;
            Panel = panel;
            Contenedor.Dock = DockStyle.Fill;
            contenedor.AutoScroll = true;
            panel.MouseClick += InsetarNodo;
            Reset();
         }

        private void InsetarNodo(object sender, MouseEventArgs e)
        {
            InsertarNodo(e.Location);
        }


        public virtual Disjktra<string> Diskjtra(Nodo<string> inicial)
        {

            if(inicial!=null)
                return new Disjktra<string>(grafo,inicial);

            throw new ArgumentNullException("El nodo iniciar no puede ser nulo");
        }


        public virtual Prim<string> Prim(Nodo<string> inicial)
        {
            if (inicial != null)
                return new Prim<string>(grafo, inicial);

            throw new ArgumentNullException("El nodo iniciar no puede ser nulo");
        }

        public Kruskal<string> Krukal()
        {
            return new Kruskal<string>(grafo);
        }




     /*
      * 
      * 
      * El valor del nodo que seria la llave en el dictionario se cambia con la referencia pero no 
      * cambia el hash donde esta ubicado
      * 
      * solucion:
      * ReMapear el dictionario, es decir insetar todas las aristas del nodo y y el nodo en si.
       
      * public void cambiarEtiqueta(Nodo<string> etiqueta, string nuevaEtiqueta)
        {
            IList<Arista<string>> aux = grafo[etiqueta];

            //todo remapear el grafo 
            Grafo.EliminarNodo(etiqueta);
            string old=etiqueta.Valor;
            etiqueta.Valor=nuevaEtiqueta;
            grafo.AdicionarNodo(etiqueta);
         /*   foreach (var item in aux)
                if(item.NodoEntrada.Valor==old )
                        grafo.AdicionarArista(etiqueta,
                
           

            throw new NotImplementedException();



        }
    */

        private void EliminarNodo_KeyUp(object sender, KeyEventArgs e)
        {


            if (e.KeyData == Keys.Delete)
            {
                var nodo = (contenedor.FormaSeleccionada as NodoVisual);
                if (nodo is NodoVisual)
                {
                    grafo.EliminarNodo(nodo.Nodo1);


                    List<Aristas> aristasDelete = new List<Aristas>();
                    for (int i = 0; i < contenedor.Shapes.Count; )
                    {
                        var forma = contenedor.Shapes.get_Item(i);
                        if (forma is Aristas)
                        {

                            var aux = forma as Aristas;
                            if (aux.Arista1.NodoEntrada.Equals(nodo.Nodo1) || aux.Arista1.NodoSalida.Equals(nodo.Nodo1))
                            {
                                panel.Controls.Remove(aux.Label);
                                contenedor.RemoveAt(i);
                                
                            }
                            else i++;
                        }
                        else i++;
                    }

                    insertarAristaAcccion.Reset();
                    panel.Controls.Remove(nodo.Etiqueta);
                    contenedor.Remove(nodo);
                    contenedor.FormaSeleccionada = null;
                    AlgunCambio = true;
                    panel.Refresh();
                    contenedor.Refresh();
                    contenedor.FormaSeleccionada = null;
                    insertarAristaAcccion.Reset();
                }
              
            }
        }
        
        
        private void InsertarNodo (Point p, string label="",string label2="")
        {
            try
            {
                if(p==null)
                    throw new Exception("El punto no puede ser nulo");
             
                if (label.Trim() == "")
                {
                    cantNodos = grafo.CantidadNodos;


                    while(grafo.ExisteNodo(new Nodo<string>("nodo" + cantNodos)))
                        cantNodos++;
                    label = "nodo" + cantNodos;
                }

                NodoVisual nuevoNodo = new NodoVisual(label, p , contenedor);

                if (label2.Trim() != "")
                    nuevoNodo.Etiqueta.Text = label2;


                while (grafo.ExisteNodo(nuevoNodo.Nodo1))
                {
                    nuevoNodo.Nodo1.Valor = "nodo" + (cantNodos++);

                    if (label2.Trim() != "")
                        nuevoNodo.Etiqueta.Text = label2;
                }

                grafo.AdicionarNodo(nuevoNodo.Nodo1);
                panel.Controls.Add(nuevoNodo.Etiqueta);
                nuevoNodo.Etiqueta.BringToFront();

                nuevoNodo.Click += new EventHandler((o, ev) =>
                {
                    try
                    {
                        insertarAristaAcccion.Accion();
                    }
                    catch (Exception error)
                    {
                        MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                });

                nuevoNodo.KeyUp += EliminarNodo_KeyUp;

                

                contenedor.FormaSeleccionada = nuevoNodo;
                contenedor.Add(nuevoNodo);
                AlgunCambio = true;
            }
            catch (Exception error)
            {
                MessageBox.Show(error.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
    }


      
        internal void Guardar(string fileName)
        {

            StreamWriter w = new  StreamWriter(fileName);
            w.WriteLine(grafo.CantidadNodos);
            foreach(var nodo in contenedor.Shapes)
                if(nodo is NodoVisual)
                    w.WriteLine((nodo as NodoVisual).ToString());

            w.WriteLine(grafo.CantidadArista/2);
            foreach (var arista in contenedor.Shapes)
                if (arista is Aristas)
                    w.WriteLine((arista as Aristas).ToString());
            
            w.Flush();
            w.Close();

        }

        internal void Abrir(string fileName)
        {

            if (!File.Exists(fileName))
                throw new FileNotFoundException("El fichero no existe");

            try
            {

                Dictionary<string, NodoVisual> diccionario = new Dictionary<string, NodoVisual>();

                StreamReader r = new StreamReader(fileName);
                int n = int.Parse(r.ReadLine());
                for (int i = 0; i < n; i++)
                {
                    var value = r.ReadLine().Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    Point localization = new Point(int.Parse(value[2]), int.Parse(value[3]));
                    InsertarNodo(localization, value[0], value[1]);

                }


                foreach (var nodos in contenedor.Shapes)
                    diccionario.Add((nodos as NodoVisual).Nodo1.Valor, nodos as NodoVisual);

                n = int.Parse(r.ReadLine());
                for (int i = 0; i < n; i++)
                {

                    var value = r.ReadLine().Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    insertarAristaAcccion.AddArista(diccionario[value[0]], diccionario[value[1]], double.Parse(value[2]));
                }

                contenedor.Refresh();
                panel.Refresh();
                r.Close();
            }
            catch (FileLoadException error)
            {
                throw new Exception("El fichero no se pudo cargar");
            }
            catch {
                throw new Exception("El fichero no tiene el formato correcto");
            }
        
        }

     
        public void Reset()
        {
            grafo = new Grafo<string>();
            contenedor.Shapes.Clear();
            panel.Controls.Clear();
            cantNodos = 0;
            panel.Controls.Add(Contenedor.MyShapeContainer);
            //ejcucion de lista de  comando para crear la arista
            insertarAristaAcccion = new InsertarArista(this);
            AlgunCambio = false;
        }
    }
}
