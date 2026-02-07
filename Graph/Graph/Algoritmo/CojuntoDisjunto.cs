using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Grafo.Algoritmo
{
    public class CojuntoDisjunto<T>
    {

        protected Dictionary<T, ElementoCojuntoDijunto<T>> elementos;

        protected int cantidadCojuntoDisjunto;

        public int CantidadCojuntoDisjunto
        {
            get { return cantidadCojuntoDisjunto; }
        }

        public void Union(T id1, T id2)
        {
            var represent1 = EncontrarCojunto(id1);
            var represent2 = EncontrarCojunto(id2);

            if(represent1.Equals(represent2))
                return;

            if (represent1.Altura > represent2.Altura)
            {
                represent2.Representante = represent1.Id;
                elementos[represent1.Id].AdicionarHijo(represent2.Id);
            }

            else if (represent2.Altura > represent1.Altura)
            {
                represent1.Representante = represent2.Id;
                elementos[represent2.Id].AdicionarHijo(represent1.Id);
            }
            else
            {
                represent1.Representante = represent2.Id;
                elementos[represent2.Id].AdicionarHijo(represent1.Id);
                represent2.Altura++;
            }

            cantidadCojuntoDisjunto--;

        }

        /// <summary>
        /// Returns The disjoinSet's represent
        /// </summary>
        public ElementoCojuntoDijunto<T> EncontrarCojunto(T id)
        {
            if(!elementos.ContainsKey(id))
                throw new ArgumentException("El identificador no exite");
            while (!elementos[id].Representante.Equals(id))
                id = elementos[id].Representante;
            return elementos[id];
        }

        /// <summary>
        /// Adds an disjoint set with one item
        /// </summary>
        /// <param name="id">the identification of the new disjoinset</param>
        public void Adicionar(T id)
        {
            if (elementos.ContainsKey(id))
                throw new ArgumentException(" El identificador ya existe");
            elementos.Add(id, new ElementoCojuntoDijunto<T>(id));
            cantidadCojuntoDisjunto++;
        }

        /// <summary>
        /// Remove the items and 
        /// </summary>
        /// <param name="id"></param>
        public void Eliminar(T id)
        {
            if (!elementos.ContainsKey(id))
                throw new ArgumentException("El identificador no existe");

            var aux = elementos[id];

            bool primero = true;
            T anterior = default(T);
            foreach (var hijo in elementos[id].HijosEnumerable)
            {
                elementos[hijo].Representante = hijo;
                if (primero)
                    primero = false;
                else 
                    Union(anterior, hijo);
                
                anterior = hijo;
            }
            elementos.Remove(id);
        }

        

        public CojuntoDisjunto()
        {
            elementos = new Dictionary<T, ElementoCojuntoDijunto<T>>();
        }




    }
}
