using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;


namespace Grafo.Algoritmo
{
    public class Kruskal<T>
    {
        protected Grafo<T> grafo;
        protected double costo;
        protected int cantidadComponentesConexas;
        
        public double Costo
        {
            get { return costo; }
        }

        public int CantidadComponentesConexas
        {
            get { return cantidadComponentesConexas; }
        }

        private List<Arista<T>> aristas;

        public List<Arista<T>> Aristas
        {
            get { return aristas.ToList<Arista<T>>(); }
        }



        public Kruskal(Grafo<T> graph)
        {
            this.grafo = graph;
            aristas = new List<Arista<T>>();

            List<Arista<T>> e = graph.AristaColeccion;
            e.Sort();
            var componenteConexa = new CojuntoDisjunto<Nodo<T>>();

            foreach (var nodo in graph.NodosColeccion)
                componenteConexa.Adicionar(nodo);
                
            for (int i = 0; i < e.Count && componenteConexa.CantidadCojuntoDisjunto != 1; i++)
            {
             
                if (!componenteConexa.EncontrarCojunto(e[i].NodoSalida).Equals(componenteConexa.EncontrarCojunto(e[i].NodoEntrada)))
                {

                    componenteConexa.Union(e[i].NodoEntrada, e[i].NodoSalida);
                    costo += e[i].Costo;
                    aristas.Add(e[i]);
                }
            }
            cantidadComponentesConexas = componenteConexa.CantidadCojuntoDisjunto;
        }

    }
}
