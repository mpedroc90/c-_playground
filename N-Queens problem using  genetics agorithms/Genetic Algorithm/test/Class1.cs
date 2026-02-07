using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using GeneticAlgorithms;

namespace test
{
    class NQueenGeneticProblems
    {
        #region Variables and Proterties 
        GeneticAlgorithm solution;
        private int n;
        public int AmountOfQueens
        {
            get { return n;  }
            set { n = value; }
        }
        private int crossingProbability;

        public int CrossingProbability
        {
            get { return crossingProbability; }
            set { crossingProbability = value; }
        }
        private int mutationProbability;

        public int MutationProbability
        {
            get { return mutationProbability; }
            set { mutationProbability = value; }
        }
#endregion


        public NQueenGeneticProblems(int n, int crossingProbability,   int mutationProbability )
        {
            this.n = n;
            this.mutationProbability = mutationProbability;
            this.crossingProbability = crossingProbability;
        }


#region Necessary Function 
        //cantidad de damas que hay sobre el tablero que no se atacan
        private int Heuristic(int[] chessboard)
        {
            int amountQ = 0;
            for (int i = 0; i < n-1; i++)
            {
                bool attack = false;
                for (int j = i + 1; j < n; j++)
                    if (chessboard[i] == chessboard[j] || chessboard[j] - j + i == chessboard[i] || chessboard[j] + j - i == chessboard[i])
                    {
                        attack = true;
                        break;
                    }
                
                if (!attack)
                    amountQ++;
            }
            return amountQ;
        }

#endregion Necessary Function         
 
        }

    }

