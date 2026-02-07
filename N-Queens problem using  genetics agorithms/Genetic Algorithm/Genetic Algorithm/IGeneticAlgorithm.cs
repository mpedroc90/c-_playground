using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GeneticAlgorithms
{
  public   interface IGeneticAlgorithm
    {
        int[] SolveProblem(int amountOfIteration);
        int Heuristic (int[] cromosome);
        List<int[]> Crossing(int[] parent1, int[] parent2);
        double CrossingProbability(int heuristic);
        List<int[]> InitialGeneration(int amount);
    }
}
