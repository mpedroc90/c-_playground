using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GeneticAlgorithms;

namespace n_Reinas
{
    class NQueenProblem
    {
        #region Variables and Proterties 
       
        // longitud del tablero
        private int n;
        public int AmountOfQueens
        {
            get { return n;  }
            set { n = value; }
        }
      
        //probabilidad de cruzamiento
        private double crossingProbability;

        public double CrossingProbability
        {
            get { return crossingProbability; }
            set { crossingProbability = value; }
        }

        //probabilidad de mutacion
        private double mutationProbability;

        public double MutationProbability
        {
            get { return mutationProbability; }
            set { mutationProbability = value; }
        }

        //Cant de generaciones
        private int amountItemOfGeneration;

        public int AmountItemOfGeneration
        {
            get { return amountItemOfGeneration; }
            set { amountItemOfGeneration = value; }
        }
        //Cant de iteraciones
        private int amountOfIteration;

        public int AmountOfIteration
        {
            get { return amountOfIteration; }
            set { amountOfIteration = value; }
        }
       
#endregion

        private Individuo hillClimbing (Individuo a)
        {
            bool flag = false;
            do
            {
              Individuo aux = (Individuo)a.Clone();
              flag = false;

                for (int i = 0; i < a.Length && !flag; i++)//por cada columna
                    for (int j = 0; j < a.Length; j++)//por cada fila
                    {
                        aux[i] = j; //modificar en la columna i donde se encuentra la dama
                        if (aux.Heuristic > a.Heuristic)
                        {
                            a = aux;
                            flag = true;
                            break;
                        }
                    }

            } while (flag);
           
            return a;

        }


        public NQueenProblem(int n, double crossProbability = 0.2, double mutationProbability = 0.5, int amountItemOfInitialGeneration = 4, int amountOfIteration = 1000)
        {
            try
            {
                if (n <= 0)
                    throw new ArgumentOutOfRangeException("Los Limites del tablero tienen que ser mayor que cero");
                this.n = n;

                if (crossProbability < 0 || crossProbability > 1)
                    throw new ArgumentOutOfRangeException("Crusses Probability  out of range ");

                if (mutationProbability < 0 || mutationProbability > 1)
                    throw new ArgumentOutOfRangeException("Mutation Probability out of rango");

                if (amountItemOfInitialGeneration <= 0)
                    throw new ArgumentOutOfRangeException("Amount of items  out of rango");

                if(amountOfIteration <=0  )
                    throw new ArgumentOutOfRangeException("Amount of iterations of genetic algorithm  out of rango");

                this.mutationProbability = mutationProbability;
                this.crossingProbability = crossProbability;
                this.amountItemOfGeneration = amountItemOfInitialGeneration;
                this.amountOfIteration = amountOfIteration;

            }
            catch (Exception e)
            {
                throw e;
            }
        }


        #region Necessary Function 
        //cantidad de damas que hay sobre el tablero que no se atacan
        private double Heuristic(int[] chessboard)//A mejor heurist mejor solucion// A menor cant de ataques mejor solucion
        {
            
            int amountQ = 1;
            for (int i = 0; i < n-1 ; i++)
                for (int j = i+1; j < n; j++)
                    if(i != j && (chessboard[i] == chessboard[j] || chessboard[j] - j + i == chessboard[i] || chessboard[j] + j - i == chessboard[i]))
                        amountQ++;
            return  (1/ (double)amountQ);
            //chessboard[i] == chessboard[j] (que las columnas no haya mas de una reina)
            // chessboard[j] - j + i == chessboard[i] (que en la diagonal no haya mas de una reina)
            //chessboard[j] + j - i == chessboard[i]  (que en la diagonal no haya mas de una reina)
        }

        private List<Individuo> InitialGeneration(int cantDeIndividuos)
        {
            List<Individuo> aux = new List<Individuo>(cantDeIndividuos);
            Random gen = new Random();
            while (aux.Count < cantDeIndividuos)
            {
                int[] cromosome = new int[n];

                for (int j = 0; j < n; j++)
                    cromosome[j] = gen.Next(0, n);
                Individuo a = new Individuo(cromosome, Heuristic);
                aux.Add(a);
            }
            return aux; 
        }


        public bool StopCondition(Individuo a)
        {
            for (int i = 0; i < a.Length - 1; i++)
                for (int j = i + 1; j < a.Length; j++)
                    if (a[i] == a[j] || a[j] - j + i == a[i] || a[j] + j - i == a[i])
                        return false;
            return true;
        }

        public Individuo Mutation(Individuo a)
        {
            int pos = new Random().Next(0,a.Length);
            a[pos]=(a[pos]+1)%n;
            return a;
        }

#endregion Necessary Function

        public Individuo Solved()
        {
            try
            {
                GeneticAlgorithm nqueen = new GeneticAlgorithm(Heuristic, Crossing.OnePoint, InitialGeneration, StopCondition, Mutation, crossingProbability, mutationProbability, amountItemOfGeneration);
               
                Individuo a =nqueen.SolveProblem(amountOfIteration);
            
          
            return hillClimbing(a);
            }
            catch (Exception e)
            {
                throw e;
            }
            
        }

    }
}
