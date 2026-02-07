using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Grafo;

namespace Grafo.Algoritmo
{
    public class Disjktra<T>
    {


        protected readonly Dictionary<Nodo<T>,Nodo<T>> camino;
        private readonly Dictionary<Nodo<T>, double> distancia;

        public Dictionary<Nodo<T>, double> Distancia
        {
            get { return distancia; }
        } 

        protected readonly  Grafo<T> grafo;
        protected DataTable pasos;

        public Disjktra(Grafo<T> grafo, Nodo<T> verticeInicial)
        {

            #region exception
            if (grafo==null)
               throw new ArgumentNullException("El grafo no puede ser nulo");

            if(verticeInicial==null)
                throw new ArgumentNullException("El vartice inicial no puede ser nulo");

            if (grafo.Vacio)
                throw new InvalidOperationException("El grafo esta vacio");

            if (!grafo.ExisteNodo(verticeInicial))
                throw new InvalidOperationException("El nodo inicial no existe");


           
         #endregion

            this.grafo = grafo;
            
        

            camino = new Dictionary<Nodo<T>, Nodo<T>> {{verticeInicial, null}};
            distancia = new Dictionary<Nodo<T>, double> { { verticeInicial, 0 } };
            


            //inicializando el algoritmo
            foreach(var nodo in grafo.NodosColeccion)
                if (grafo.ExistArista(verticeInicial, nodo) && !nodo.Equals(verticeInicial) )
                {
                    if(!distancia.ContainsKey(nodo))
                    {
                        distancia.Add(nodo,grafo[verticeInicial,nodo].Costo);
                        camino.Add(nodo, verticeInicial);
                    }
                    else 
                        distancia.Add(nodo,double.PositiveInfinity);

                } 
             
                
            
            
            var marca = new HashSet<Nodo<T>> { verticeInicial };
    
            while (true)
            {


                var temp = MinTemp(distancia, marca);

                if (temp == null)
                    break;

                marca.Add(temp);

                //relajar la arista
                 foreach (var arista in grafo[temp])
                    if (!marca.Contains(arista.NodoEntrada)) 
                    {
                        if (!distancia.ContainsKey(arista.NodoEntrada))
                        {
                            distancia.Add(arista.NodoEntrada, distancia[temp] + arista.Costo);
                            camino.Add(arista.NodoEntrada, temp);
                        }
                        else if (distancia[arista.NodoEntrada] > distancia[temp] + arista.Costo)
                        {
                            distancia[arista.NodoEntrada] = distancia[temp] + arista.Costo;
                            camino[arista.NodoEntrada]= temp;
                        }
                    }

                
            }
        }

     
     

        /// <summary>
        /// The path between the node initial and the specify in params
        /// </summary>
        public virtual LinkedList<Nodo<T>> Path( Nodo<T> nodo  )
        {
            if (!grafo.ExisteNodo(nodo))
                throw new InvalidOperationException("El nodo no exite");
            
            if(!ExisteCamino(nodo))
                throw new InvalidOperationException("The path doesnt exist");

            Nodo<T> actual=nodo;
            var cammino= new LinkedList<Nodo<T>>();
            while(actual!=null)
            {
                cammino.AddFirst(actual);
                actual = this.camino[actual];
            }

            return cammino;
        }

        public virtual bool ExisteCamino(Nodo<T> nodo)
        {
            return camino.ContainsKey(nodo);
        }

        private Nodo<T> MinTemp(Dictionary<Nodo<T>, double> distancia, HashSet<Nodo<T>> marca)
        {
            Nodo<T> aux = null;
            double min = double.PositiveInfinity;

            foreach(var arista in distancia.Keys)
                if (!marca.Contains(arista) && distancia[arista] < min)
                {
                    aux = arista;
                    min = distancia[arista];
                }

            return aux;
        }

        public double this[Nodo<T> index]
        {
            get {
                if (index == null)
                    throw new ArgumentNullException("El indice no debe ser nulo");

                if (!distancia.ContainsKey(index))
                    throw new IndexOutOfRangeException("El indice no existe");

                return distancia[index];


            }
        }
    }
}
