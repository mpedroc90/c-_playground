using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic.PowerPacks;
using System.Windows.Forms;
using Grafo;



namespace Visual
{
    public delegate void InsertAristaCadena();


    //me base en el patro de diseño command, o al menos una aproximacion
    public class InsertarArista
    {
        NodoVisual primerNodo;
        NodoVisual segundoNodo;
        Grafo<string> grafo;

        public InsertAristaCadena Accion;

        private Mapa mapa;

        public InsertarArista(Mapa mapa)
        
        {   this.mapa = mapa;
        Accion = SeleccionarPrimerNodo;
            
        }

        private void SeleccionarPrimerNodo()
        {

            if ((mapa.Contenedor.FormaSeleccionada as NodoVisual) != null && mapa.Contenedor.FormaSeleccionada is NodoVisual)
                primerNodo = (NodoVisual)mapa.Contenedor.FormaSeleccionada;
            else return; 

            Accion = SeleccionarSegundoNodo;
        }

        private void SeleccionarSegundoNodo()
        {

            if ((mapa.Contenedor.FormaSeleccionada as NodoVisual) != null && mapa.Contenedor.FormaSeleccionada is NodoVisual)
                segundoNodo = (NodoVisual)mapa.Contenedor.FormaSeleccionada;
            else return;

            AddArista();
            Accion = SeleccionarPrimerNodo;
        }

        public void AddArista()
        {
            AddArista(primerNodo, segundoNodo);
        }



        public void AddArista(NodoVisual primerNodo, NodoVisual segundoNodo , double cost=1.0)
        {

            Aristas aux = new Aristas(primerNodo, segundoNodo, mapa.Contenedor,cost);
            mapa.Grafo.AdicionarArista(aux.Arista1);
            mapa.Grafo.AdicionarArista(aux.Arista2);
            mapa.Contenedor.Add(aux);
            mapa.Panel.Controls.Add(aux.Label);
            aux.KeyUp += EliminarArista_KeyUp;
            primerNodo = null;
            segundoNodo = null;
            mapa.AlgunCambio = true;

        }



        private void EliminarArista_KeyUp(object sender, KeyEventArgs e)
        {


            if (e.KeyData == Keys.Delete)
            {
                if (mapa.Contenedor.FormaSeleccionada is Aristas)
                {
                    mapa.Grafo.EliminarArista((mapa.Contenedor.FormaSeleccionada as Aristas).Arista1.NodoEntrada, (mapa.Contenedor.FormaSeleccionada as Aristas).Arista1.NodoSalida);
                    mapa.Grafo.EliminarArista((mapa.Contenedor.FormaSeleccionada as Aristas).Arista1.NodoSalida, (mapa.Contenedor.FormaSeleccionada as Aristas).Arista1.NodoEntrada);
                    mapa.Panel.Controls.Remove((mapa.Contenedor.FormaSeleccionada as Aristas).Label);
                    mapa.Contenedor.Remove(mapa.Contenedor.FormaSeleccionada);
                    mapa.Contenedor.FormaSeleccionada = null;
                    mapa.AlgunCambio=true;
                }
            }
        }

        public void Reset()
        {
            Accion = SeleccionarPrimerNodo;
            primerNodo = null;
            segundoNodo = null;

        }
        

      




    }
}
