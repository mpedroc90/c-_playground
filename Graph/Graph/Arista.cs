using System;

namespace Grafo
{


    /// <summary>
    /// Represent a Egde in a Graph
    /// </summary>
    public class Arista<T>:IComparable<Arista<T>>
    {


        protected Nodo<T> nodoSalida;
        protected Nodo<T> nodoEntrada;

       
        public virtual double Costo
        {
            get; set;
        }
        
        public virtual Nodo<T> NodoSalida
        {
            get {
                return nodoSalida;
            }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("El nodo no puede ser nulo");
                nodoSalida = value;
            }
        }
        
        public virtual Nodo<T> NodoEntrada
        {
            get
            {
                return nodoEntrada;
            }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("El nodo no puede ser nulo");
                nodoEntrada = value;
            }
        }


       
        public Arista(Nodo<T> nodoSalida, Nodo<T> nodoEntrada, double cost=1)
        {
            Costo = cost;
            NodoSalida = nodoSalida;
            NodoEntrada = nodoEntrada;
        }

       
     
        public virtual int CompareTo(Arista<T> other)
        {
            return Costo.CompareTo(other.Costo);
        }

        public override String ToString()
        {
            return NodoSalida.ToString() + " " + NodoEntrada.ToString() + " " + Costo;
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        public override bool Equals(object obj)
        {
            if(obj==null)
                throw  new ArgumentNullException("El objeto no puede ser nulo");
            
            if((obj as Arista<T>)==null)
                throw  new ArgumentException("El objeto debe ser una instacia de arista");
            
            var aux = (Arista<T>) obj;
            
            return NodoEntrada.Equals(aux.nodoEntrada) && NodoSalida.Equals(aux.NodoSalida) && Costo == aux.Costo;
        }
    
    }
}
