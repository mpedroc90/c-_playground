using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GeneticAlgorithms
{

   public  delegate double HeuristicDelegate(int[] cromosome);
  
   public delegate List<Individuo> CrossingDelegate(Individuo parent1, Individuo parent2, HeuristicDelegate h);

  // public delegate double CrossingProbabilityDelegate(int heuristic);

   public delegate List<Individuo> InitialGenerationDelegate(int n);

   public delegate bool StopConditionDelegate(Individuo a);

   public delegate Individuo MutationDelegate(Individuo a);


   


     public class GeneticAlgorithm{
      
        #region Variable and Properties
        
        protected int amountItemOfInitialGeneration;
        
        private double crossProbability;
        private double mutationProbability;

        public double CrossProbability
        {
            get { return crossProbability; }
            set { crossProbability = value; }
        }

        public double MutationProbability 
        {
            get { return mutationProbability; }
            set { mutationProbability = value; }
        }

        #endregion 

        #region Delegates

            protected HeuristicDelegate heuristic;
            protected CrossingDelegate crossing;
        //    protected CrossingProbabilityDelegate crossingProbabilty;
            protected InitialGenerationDelegate initialGeneration;
            protected StopConditionDelegate stopCondition;
            protected MutationDelegate mutation;
          
        #endregion 

        //, CrossingProbabilityDelegate crossingProbabilty
        public GeneticAlgorithm(HeuristicDelegate heuristic, CrossingDelegate crossing, InitialGenerationDelegate initialGeneration, StopConditionDelegate stopCondition, MutationDelegate mutation , double crossProbability = 0.5, double mutationProbability = 0.2, int amountItemOfInitialGeneration=4)          {
          
            
            if (heuristic == null)
                throw new ArgumentNullException("The delegate heuristic must not be null");
            if (crossing == null)
                throw new ArgumentNullException("The delegate crossing must not be null");

           /* 
            * if ( crossingProbabilty == null)
                throw new ArgumentNullException("The delegate  crossingProbabilty must not be null");
            */

            if (initialGeneration == null)
                throw new ArgumentNullException("The delegate  initialGeneration must not be null");
            if (stopCondition == null)
                throw new ArgumentNullException("The delegate  stopCondition  must not be null");
            if (mutation == null)
                throw new ArgumentNullException("The delegate  mutation  must not be null");
            if (crossProbability < 0 || crossProbability > 1)
                throw new ArgumentOutOfRangeException("Crusses Probability  out of range ");
            
            if (mutationProbability < 0 || mutationProbability > 1)
                throw new ArgumentOutOfRangeException("Mutation Probability out of rango");

            if(amountItemOfInitialGeneration<=0)
                throw new ArgumentOutOfRangeException("Amount of items  out of rango");


            this.heuristic = heuristic;
            this.crossing = crossing;
            //this.crossingProbabilty = crossingProbabilty;
            this.initialGeneration=initialGeneration;
            this.crossProbability = crossProbability;
            this.mutationProbability = mutationProbability;
            this.amountItemOfInitialGeneration = amountItemOfInitialGeneration;
            this.stopCondition = stopCondition;
            this.mutation = mutation;
       }


        private int Compare(Individuo x, Individuo y)
        {
            double r = x.Heuristic - y.Heuristic;
            if (r > 0)
                return 1;
            else
                return (r < 0) ? -1 : 0;
        }


        protected List<Individuo> NextGeneration(List<Individuo> childs, List<Individuo> parent) 
        {

            List<Individuo> aux = new List<Individuo>();
            
            //crear la ruleta 
           double sumOfHeuristic = 0;
            foreach (Individuo value in childs)
            {
                aux.Add(value);
                sumOfHeuristic += value.Heuristic;
            }

            foreach (Individuo value in parent)
            {
                aux.Add(value);
                sumOfHeuristic += value.Heuristic;
            }

            Sorting.QuickSort(aux);
          



            List<Individuo> newGeneration = new List<Individuo>();
            //pasar el mejor a la siguiente generacion 
            newGeneration.Add(aux[aux.Count - 1]);
            
            //Darle vuelta a la ruleta. Se puede mejorar utilizando binary search.
            Random number = new Random();

            while (newGeneration.Count < amountItemOfInitialGeneration)
            {
                double newRandomNumber = 1-number.NextDouble();

                double x = 0;
                for (int i = 0; i < aux.Count -1 ; i++)
                {    
                    x+=aux[i].Heuristic /(double)sumOfHeuristic;
                    if (x  > newRandomNumber)
                    {
                        newGeneration.Add(aux[i]);
                        break;
                    }
                }
                
            }
            return newGeneration; 
    }


        protected bool Reproduction(List<Individuo> childs, List<Individuo> parent,  out Individuo Sol )
        {

            Random generatePosition = new Random();
            Random probability = new Random();

            while (childs.Count < amountItemOfInitialGeneration)
            {
                
              

                double p = probability.NextDouble();

                if (p < crossProbability)
                {
                    int firstChild = generatePosition.Next(0, amountItemOfInitialGeneration - 1);
                    int secondChild = generatePosition.Next(0, amountItemOfInitialGeneration - 1);
                    List<Individuo> aux = crossing(parent[firstChild], parent[secondChild],heuristic);


                    for (int j = 0; j < aux.Count && childs.Count < amountItemOfInitialGeneration; j++)
                    {
                        if (stopCondition(aux[j]))
                        {
                            Sol = aux[j];
                            return true;
                        }
                      
                            childs.Add(aux[j]);
                    }

                    if (childs.Count == amountItemOfInitialGeneration)
                        break;

                }

                
                p = probability.NextDouble();
                if (p <  mutationProbability && childs.Count < amountItemOfInitialGeneration)
                {
                    int MutationChild = generatePosition.Next(0, amountItemOfInitialGeneration - 1);
                    Individuo m = mutation(parent[MutationChild]);
                    
                    if(stopCondition(m))
                    {
                      Sol = m;
                      return true;
                    }

                   childs.Add(m);
                }

            }
            Sol = null; 
            return false;
        }
             
        public Individuo SolveProblem(int amountOfIteration)
        {
            List<Individuo> parent = initialGeneration(amountItemOfInitialGeneration);
            List<Individuo> childs = new List<Individuo>(amountItemOfInitialGeneration);
           
            //generacion 
            for (int i = 0; i < amountOfIteration; i++)
            {
                Individuo bestInd;
                bool isSolved= Reproduction(childs, parent, out bestInd);
                if (isSolved)
                    return bestInd;
                
                NextGeneration(childs, parent);
            }


            //despues de la ultima generacion elegir el mejor individuo
            double heuristicaMejor = childs[0].Heuristic;
            int pos = 0;    
            for (int i=1 ; i<childs.Count ; i++ )
                if (childs[i].Heuristic > heuristicaMejor)
                {
                     heuristicaMejor=childs[i].Heuristic ;
                     pos = i;
                }
            for (int i = 0; i < parent.Count; i++)
                if (parent[i].Heuristic > heuristicaMejor)
                {
                    heuristicaMejor = parent[i].Heuristic;
                    pos = parent.Count+i;
                }
            
            return (pos - childs.Count >= 0) ? parent[pos - childs.Count] : childs[pos];

        }


      




        
    }
}

