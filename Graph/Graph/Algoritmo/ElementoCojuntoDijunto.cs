using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Grafo.Algoritmo
{
    /// <summary>
    /// Represent a item of the disjoin set abstract data type
    /// </summary>
    public  class ElementoCojuntoDijunto<T>
    {
        protected List<T> hijo;

        protected T representante;
        protected int altura;

        protected T id;

        public virtual T Representante
        {
            get { return representante; }
            set { representante = value; }
        }

        public virtual int Altura
        {
            get { return altura; }
            set { altura = value; }
        }

        public virtual T Id
        {
            get{ return id;}
        }

        public IEnumerable<T> HijosEnumerable
        {
            get { return hijo; }
        }

        public void AdicionarHijo(T identification)
        {
            hijo.Add(identification);
        }

        public void EliminarHijo(T identification)
        {
            if(!hijo.Remove(identification))
                throw new ArgumentException("El identificador no existe");
        }

        public ElementoCojuntoDijunto(T id)
        {
            this.id = id;
            altura = 0;
            representante = id;
            hijo=new List<T>();
        }

        public override string ToString()
        {
            return Id.ToString();
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        public override bool Equals(object obj)
        {
            return (obj is ElementoCojuntoDijunto<T>) && GetHashCode() == obj.GetHashCode();
        }
    }
}
