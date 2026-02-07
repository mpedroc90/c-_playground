using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Grafo;

namespace Grafo.Algoritmo
{
    public class Prim<T>
    {
        List<Arista<T>> aristas;
        
        protected Grafo<T> grafo;
        protected HashSet<Nodo<T>> marca;

        public List<Arista<T>> Aristas
        {
            get { return aristas.ToList<Arista<T>>(); }
        }

        public double Cost
        {
            get;
            protected set;
        }

        public int CantidadComponentesConexas
        {
            get;
            protected set;
        }

        public Prim(Grafo<T> grafo, Nodo<T> verticeInicial)
        {
            if (grafo.Vacio)
                throw new InvalidOperationException("El grafo esta vacio");
            if (grafo == null)
                throw new ArgumentNullException("El grafo no puede ser nulo");
              
            this.grafo = grafo;
            Cost=0;
            CantidadComponentesConexas = 0;
            marca = new HashSet<Nodo<T>>();
            aristas = new List<Arista<T>>();

            Ejecutar(verticeInicial);
            CantidadComponentesConexas = 1;

            foreach (var nodo in grafo.NodosColeccion)
                if (!marca.Contains(nodo))
                {
                    CantidadComponentesConexas++;
                    Ejecutar(nodo);
                }

         
        }


        private void Ejecutar(Nodo<T> verticeInicial)
        {
          

            if (verticeInicial == null)
                throw new ArgumentNullException("El vartice inicial no puede ser nulo");

            if (!grafo.ExisteNodo(verticeInicial))
                throw new InvalidOperationException("El nodo inicial no existe");

            marca.Add(verticeInicial);

            var camino = new Dictionary<Nodo<T>, Nodo<T>> { { verticeInicial, null } };
            var distancia = new Dictionary<Nodo<T>, double> { { verticeInicial, 0 } };




            //inicializando el algoritmo
            foreach (var nodo in grafo.NodosColeccion)
                if(!marca.Contains(nodo))
                    if (grafo.ExistArista(verticeInicial, nodo))
                    {
                        if (!distancia.ContainsKey(nodo))
                        {
                            distancia.Add(nodo, grafo[verticeInicial, nodo].Costo);
                            camino.Add(nodo, verticeInicial);
                        }
                        else
                        {
                            distancia.Add(nodo, double.PositiveInfinity);
                            camino.Add(nodo, verticeInicial);
                        }


                    }

       
            
            while (true)
            {


                var temp = MinTemp(distancia, marca);
                if (temp == null)
                    return;

                marca.Add(temp);
                aristas.Add(grafo[camino[temp], temp]);
                Cost += aristas.Last().Costo;

                //relajar la arista
                foreach (var arista in grafo[temp])
                    if (!marca.Contains(arista.NodoEntrada))
                    {
                        if (!distancia.ContainsKey(arista.NodoEntrada))
                        {
                            distancia.Add(arista.NodoEntrada, arista.Costo);
                            camino.Add(arista.NodoEntrada, temp);
                        }
                        else if (distancia[arista.NodoEntrada] > arista.Costo)
                        {
                            distancia[arista.NodoEntrada] = arista.Costo;
                            camino[arista.NodoEntrada] = temp;
                        }
                    }


            }

        }

        private Nodo<T> MinTemp(Dictionary<Nodo<T>, double> distancia, HashSet<Nodo<T>> marca)
        {
            Nodo<T> aux = null;
            double min = double.PositiveInfinity;

            foreach (var arista in distancia.Keys)
                if (!marca.Contains(arista) && distancia[arista] < min)
                {
                    aux = arista;
                    min = distancia[arista];
                }

            return aux;
        }



    }
}

