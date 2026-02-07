using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GeneticAlgorithms
{
    public static  class Crossing
    {
        static public List<Individuo> OnePoint(Individuo parent1, Individuo parent2,HeuristicDelegate heuristica)  
        {
            if (parent1 == null || parent2 == null)
                throw new ArgumentNullException("Any of cromosome must be null");
            
            if (parent1.Length != parent2.Length)
                throw new ArgumentException("The length of the cromosome are must be the same");
            if(heuristica==null)
                throw new ArgumentException("The heuristic must not be null");

            Random generateNumber = new Random();
            
            int pivot = generateNumber.Next(0, parent1.Length - 1);

            
            int[] ch1 = new int[parent1.Length];
            int[] ch2 = new int[parent1.Length];

            for (int i = 0; i <pivot; i++)
            {
                ch2[i] = parent1[i];
                ch1[i] = parent2[i];
            }

            for (int i = pivot;   i < parent1.Length; i++)
            {
                ch1[i] = parent1[i];
                ch2[i] = parent2[i];
            }

            Individuo child1 = new Individuo(ch1, heuristica);

            Individuo child2 = new Individuo(ch2, heuristica);

            List<Individuo> children = new List<Individuo>(2);

            children.Add(child1);
            children.Add(child2);
            return children;
        }

        static public List<Individuo> TwoPoint(Individuo parent1, Individuo parent2)
        {
            if (parent1 == null || parent2 == null)
                throw new ArgumentNullException("Any of cromosome must be null");

            if (parent1.Length != parent2.Length)
                throw new ArgumentException("The length of the cromosome are must be the same");

            Random generateNumber = new Random();

            int pivot1 = generateNumber.Next(0, parent1.Length - 1);
            int pivot2 = generateNumber.Next(0, parent1.Length - 1);

            if (pivot1 > pivot2)
            {
                int aux = pivot1;
                pivot1  = pivot2;
                pivot2 = aux;
            }



            Individuo child1 = (Individuo)parent1.Clone();
            Individuo child2 = (Individuo)parent2.Clone();

            for (int i = pivot1; i <= pivot2 ; i++)
            {
                int aux = child1[i];
                child1[i] = child2[i];
                child2[i] = aux;
            }

            List<Individuo> children = new List<Individuo>(2);
            children.Add(child1);
            children.Add(child2);
            
            return children;
        }
     
        static public List<Individuo> Uniforme(Individuo parent1, Individuo parent2) 
        {
            throw new NotImplementedException("falta como calcular la heuristica del individuo");
          /*  if (parent1 == null || parent2 == null)
                throw new ArgumentNullException("Any of cromosome must be null");

            if (parent1.Length != parent2.Length)
                throw new ArgumentException("The length of the cromosome are must be the same");


            Random generateNumber = new Random();
            int[] child1 = new int[parent1.Length];


            for (int i = 0 ; i <= parent1.Length ; i++)
            {
                int pivot1 = generateNumber.Next(0, 1);
                child1[i] =pivot1==0? parent1[i] :parent2[i];
           }



            
            //children.Add(new Individuo(child1);
            return children;
           */ 
        }



    }
}
