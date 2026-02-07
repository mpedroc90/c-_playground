using System;   
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Grafo
{

    public class Grafo<T>
    {

        protected Dictionary<KeyValuePair<Nodo<T>,Nodo<T>>, Arista<T>> MatrizAdyacencia;
        protected Dictionary<Nodo<T>, IList<Arista<T>>> ListaAdyacencia;

        

        public Grafo()
        {
            
            MatrizAdyacencia = new Dictionary<KeyValuePair<Nodo<T>, Nodo<T>>, Arista<T>>();
            ListaAdyacencia = new Dictionary<Nodo<T>,IList<Arista<T>>>();
        }


        public virtual Arista<T> this[Nodo<T> nodoSalida, Nodo<T> nodoEntrada]
        {
            get
            {
                if (ExistArista(nodoSalida, nodoEntrada))
                    return MatrizAdyacencia[new KeyValuePair<Nodo<T>, Nodo<T>>(nodoSalida, nodoEntrada)];
                throw new ArgumentException("La arista no existe");
            }
        }


        public virtual IList<Arista<T>> this[Nodo<T> node]
        {
            get
            {
                if (ExisteNodo(node))
                    return ListaAdyacencia[node];
                throw new ArgumentException("El nodo no existe");
            }
        }

        public virtual List<Arista<T>> AristaColeccion
        {
            get
            {
                //linq 
                //=> expresion lambda
                List<Arista<T>> aux = new List<Arista<T>>();
                foreach (var nodo in ListaAdyacencia.Keys)
                    foreach (var arista in ListaAdyacencia[nodo])
                        aux.Add(arista);
                return aux;

                

            }
        }


        public virtual List<Nodo<T>> NodosColeccion
        {
            get
            {
                return ListaAdyacencia.Keys.ToList();
            }
        }


        /// <summary>
        /// return the amount of nodes in the graoh
        /// </summary>
        public   virtual int CantidadNodos
        {
            get
            {
                return ListaAdyacencia.Count;
            }

        }

        /// <summary>
        /// return the amount the Arista of the graph
        /// </summary>
        public virtual int CantidadArista
        {
            get
            {
                return MatrizAdyacencia.Count;
            }

        }

        /// <summary>
        /// verify if the graph is empty
        /// </summary>
         public virtual bool Vacio
        {
            get { return CantidadNodos == 0; }
        }

       
        public virtual void AdicionarNodo(Nodo<T> nodo)
        {
            if (ExisteNodo(nodo))
                throw new InvalidOperationException("El nodo ya existe");
            ListaAdyacencia.Add(nodo, new List<Arista<T>>());
        }


      
        public virtual void AdicionarNodo(T valor)
        {
            AdicionarNodo(new Nodo<T>(valor));
        }


    
        public virtual void AdicionarArista(Nodo<T> nodoSalida, Nodo<T> nodoEntrada, double costo = 1)
        {
            if (ExistArista(nodoSalida, nodoEntrada))
                throw new ArgumentException("La arista ya existe");

            var aux = new KeyValuePair<Nodo<T>, Nodo<T>>(nodoSalida, nodoEntrada);
            var e = new Arista<T>(nodoSalida, nodoEntrada, costo);

            MatrizAdyacencia.Add(aux, e);
            ListaAdyacencia[nodoSalida].Add(e);
        }


        public virtual void AdicionarArista(T nodoSalida, T nodoEntrada, double costo = 1)
        {
            Nodo<T> s = new Nodo<T>(nodoSalida);
            Nodo<T> e = new Nodo<T>(nodoEntrada);

            if (ExistArista(s,e))
                throw new ArgumentException("La Arista ya existe");

            var aux = new KeyValuePair<Nodo<T>, Nodo<T>>(s,e);
            var arista = new Arista<T>(s,e, costo);

            MatrizAdyacencia.Add(aux, arista);
            ListaAdyacencia[s].Add(arista);
        }


     




        /// <summary>
        /// Remove a node
        /// </summary>
        /// <param name="nodo">indentification</param>
        public virtual void EliminarNodo(Nodo<T> nodo)
        {
           

            if(!ExisteNodo(nodo))
                throw new ArgumentException("El nodo no exite");

            List<Arista<T>> aux = new List<Arista<T>>();
            foreach (var arista in MatrizAdyacencia.Values)
                if (arista.NodoEntrada.Equals(nodo) || arista.NodoSalida.Equals(nodo))
                    aux.Add(arista);
            foreach(var arista in aux)
                 EliminarArista(arista.NodoSalida, arista.NodoEntrada);

            ListaAdyacencia.Remove(nodo);

        }

        /// <summary>
        /// remnove the Arista form nodeout to nodeIn
        /// </summary>
        public virtual  void EliminarArista(Nodo<T> nodoSalida, Nodo<T> nodoEntrada)
        {

            var aux = this[nodoSalida, nodoEntrada];
            MatrizAdyacencia.Remove(new KeyValuePair<Nodo<T>, Nodo<T>>(nodoSalida, nodoEntrada));
            ListaAdyacencia[nodoSalida].Remove(aux);
            
        }

        /// <summary>
        /// Clear the graph
        /// </summary>
        public virtual void Limpiar()
        {
            MatrizAdyacencia.Clear();
            ListaAdyacencia.Clear();
        }

        /// <summary>
        /// Verify if a node exist 
        /// </summary>
        public virtual bool ExisteNodo(Nodo<T> nodo)
        {
            return ListaAdyacencia.ContainsKey(nodo);
        }

        /// <summary>
        /// Verify if there is an Arista between node nodeOut and the nodeIn
        /// </summary>
        public virtual  bool ExistArista(Nodo<T> nodoSalida, Nodo<T> nodoEntrada)
        {
            if (!ExisteNodo(nodoSalida))
                throw new ArgumentException("El nodo de salida no existe");

            if (!ExisteNodo(nodoEntrada))
                throw new ArgumentException("El nodo de entrada no existe");

            var aux = new KeyValuePair<Nodo<T>, Nodo<T>>(nodoSalida, nodoEntrada);
            return MatrizAdyacencia.ContainsKey(aux);
        }

      
        public void AdicionarArista(Arista<T> arista)
        {
            if (arista == null)
                throw new ArgumentNullException("Debe instaciar la arista");

            if (ExistArista(arista.NodoSalida, arista.NodoEntrada))
                throw new ArgumentException("La Arista ya existe");

            var aux = new KeyValuePair<Nodo<T>, Nodo<T>>(arista.NodoSalida, arista.NodoEntrada);
        

            MatrizAdyacencia.Add(aux, arista);
            ListaAdyacencia[arista.NodoSalida].Add(arista);
           
        }
    }
}

