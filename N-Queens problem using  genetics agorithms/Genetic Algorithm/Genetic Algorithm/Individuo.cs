using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GeneticAlgorithms
{
   public  class Individuo : ICloneable
   {
        #region Variables  and proprety
        private int[] cromosome;
        private double heuristic;

        
        private HeuristicDelegate h;

        public double Heuristic
        {
            get { return heuristic; }
        }

        public int this[int index]
        {
            get
            {
                if (index >= 0 && index < cromosome.Length)
                    return cromosome[index];
                else
                    throw new IndexOutOfRangeException("The index must be in the rank 0 " + (cromosome.Length - 1));

            }

            set
            {
                if (index >= 0 && index < cromosome.Length)
                {
                    cromosome[index] = value;
                    heuristic = h(cromosome);
                }
                else
                    throw new IndexOutOfRangeException("The index must be in the rank 0 " + (cromosome.Length - 1));

            }
        }



    #endregion


        #region Constructors
        public Individuo(int[] cromosome, HeuristicDelegate heuristic)
        {
            if (cromosome == null)
                throw new ArgumentNullException("The cromosome could not be null");
            if (heuristic == null)
                throw new ArgumentNullException("The heuristic could not be null");

            this.cromosome = (int[])cromosome.Clone();
            this.heuristic = heuristic(cromosome);
            h = heuristic;
        }
        //protected Individuo(int[] cromosome, double heuristic)
        //{
        //    if (cromosome == null)
        //        throw new ArgumentNullException("The cromosome could not be null");
        //    this.cromosome = (int[])cromosome.Clone();
        //    this.heuristic = heuristic;

        //}
        #endregion

        #region functions

       //private double MyHeuristic()
       // {
       //     return h(cromosome);
       // }
            
        public override string ToString()
        {
            string aux = ""; 
            foreach (int value in cromosome)
                aux += value + " ";
            return aux.Trim();
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        public int Length
        {
            get { return cromosome.Length; }
        }


        public object Clone()
        {
            return new Individuo(cromosome, h);
        }

        #endregion

     
   }


}