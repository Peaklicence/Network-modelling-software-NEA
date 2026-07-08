using System;

namespace Dijkstra_prototype
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int source = 0;
            int connection_constant = 3; // 1/(connection_constant -1) is the probability of a node having a connection to another node
            int arc_weighting_constant = 10; // (arc_weighting_constant -1) is the maximum weight an arc can have
            int number_of_nodes = 10;
            int[,] matrix = new int[number_of_nodes, number_of_nodes];

            matrix = ConstructMatrix(matrix, connection_constant, arc_weighting_constant);

            OutputMatrix(matrix);

            Dijkstra(matrix, source);

        }

        static int[,] ConstructMatrix(int[,] matrix, int connection_constant, int arc_weighting_constant)
        {
            Random random = new Random();
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                matrix[i, i] = 0;
                for (int j = 0; j < i; j++)
                {
                    int connection = random.Next(1,connection_constant);
                    if (connection == 1)
                    {
                        int weight = random.Next(1, arc_weighting_constant);
                        matrix[i, j] = weight;
                        matrix[j, i] = weight;
                    }
                    else
                    {
                        matrix[i, j] = -1;
                        matrix[j, i] = -1;
                    }
                }
            }
            return matrix;
        }

        static void OutputMatrix(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                string output = "";
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] == -1)
                    { output += ($"{matrix[i, j]} "); }
                    else { output += ($" {matrix[i, j]} "); }
                }
                Console.WriteLine(output);
            }
        }


        static void Dijkstra(int[,] matrix, int source)
        {
            List<int> unvisited_nodes = new List<int>();
            List<int> previous_nodes = new List<int>();
            int[,] dijkstraMatrix = new int[matrix.GetLength(0), matrix.GetLength(1)];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                unvisited_nodes.Add(i);
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    dijkstraMatrix[i, j] = -1;
                }
            }
            dijkstraMatrix[source, source] = 0;

            while (unvisited_nodes.Count > 0)
            {
                
            }
            
        }

    }
}