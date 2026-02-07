using System;
using System.Collections.Generic;

namespace Grafo
{
    
    public class Nodo<T>
    {
        protected T valor;

        public virtual  T Valor
        {
            get { return this.valor; }
            set { this.valor = value; }
        }


        public Nodo(T valor)
        {
            Valor = valor;
        }




        // override object.Equals
        public override bool Equals(object obj)
        {
          

            if (obj == null || GetType() != obj.GetType())
                return false;
            
            return (obj is Nodo<T>) && (obj as Nodo<T>).Valor.Equals(Valor);
           
        }

        // override object.GetHashCode
        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }


        public override string ToString()
        {
            return Valor.ToString();
        }
       
        
        

       
   }
}
