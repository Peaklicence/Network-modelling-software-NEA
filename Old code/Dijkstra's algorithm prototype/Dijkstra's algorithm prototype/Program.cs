using System;
using System.Globalization;
using System.Runtime.InteropServices;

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

            int[,] dijkstraMatrix = Dijkstra(matrix, source);

            OutputDijkstraData(number_of_nodes, dijkstraMatrix);
        }

        static int[,] ConstructMatrix(int[,] matrix, int connection_constant, int arc_weighting_constant)
        {
            Random random = new Random();
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                matrix[i, i] = 0;
                for (int j = 0; j < i; j++)
                {
                    int connection = random.Next(1, connection_constant);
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
                    if (matrix[i, j] == -1 || matrix[i, j] > 9)
                    { output += ($"{matrix[i, j]} "); }
                    else { output += ($" {matrix[i, j]} "); }
                }
                Console.WriteLine(output);
            }
        }


        static int[,] Dijkstra(int[,] matrix, int source)
        {
            int matrixSize = matrix.GetLength(0);
            int[] previousNode = new int[matrixSize];
            int[] shortestDistance = new int[matrixSize];
            bool[] nodeVisited = new bool[matrixSize];
            int[,] dijkstraMatrix = new int[matrixSize, matrixSize];


            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                previousNode[i] = -1;
                nodeVisited[i] = false;
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    dijkstraMatrix[i, j] = matrix[i, j];
                }
            }
            int remainingNodes = nodeVisited.GetLength(0);
            int nodeIndex = source;

            //Console.WriteLine(remainingNodes);

            while (remainingNodes > 0)
            {
                int lowestConnected = int.MaxValue;

                int addValue = dijkstraMatrix[0, nodeIndex];
                for (int i = 1; i < matrixSize; i++)
                {
                    if (dijkstraMatrix[i, nodeIndex] != -1)
                    {
                        int newValue = dijkstraMatrix[i, nodeIndex] + addValue;
                        dijkstraMatrix[i, nodeIndex] = newValue;
                        //Console.WriteLine("new value " + dijkstraMatrix[i, nodeIndex]);
                    }
                }
                nodeVisited[nodeIndex] = true;
                remainingNodes--;
                //Console.WriteLine("node index " + nodeIndex);
                //Console.WriteLine("add value " + addValue);
                //OutputMatrix(dijkstraMatrix);
                //Console.WriteLine();

                int nodeIndexTemp = 0;
                for (int i = 0; i < matrixSize; i++)
                {
                    for (int j = 0; j < matrixSize; j++)
                    {
                        if (!nodeVisited[i] && nodeVisited[j] && dijkstraMatrix[i, j] < lowestConnected && dijkstraMatrix[i, j] > -1)
                        {
                            lowestConnected = dijkstraMatrix[i, j];
                            nodeIndexTemp = i;
                        }
                    }
                }
                nodeIndex = nodeIndexTemp;
                dijkstraMatrix[0, nodeIndex] = lowestConnected;
            }
            for (int i = 0; i < matrixSize; i++)
            {
                for (int j = 0; j < matrixSize; j++)
                {
                    if (dijkstraMatrix[i, j] < 0) { dijkstraMatrix[i, j] = -1;}
                }
            }
            dijkstraMatrix[source, source] = 0;
            Console.WriteLine();
            OutputMatrix(dijkstraMatrix);
            Console.WriteLine();

            return dijkstraMatrix;
        }

        static void OutputDijkstraData(int matrixSize, int[,] dijkstraMatrix)
        {
            int[] shortestDistance = new int[matrixSize];
            int[] previousNode = new int[matrixSize];
            for (int i = 0; i<matrixSize; i++)
            {
                shortestDistance[i] = -1;
                previousNode[i] = -1;
            }
            for (int i = 0; i < matrixSize; i++)
            {
                shortestDistance[i] = dijkstraMatrix[0, i];
            }

            for (int i = 0; i < matrixSize; i++)
            {
                for (int j = 0; j < matrixSize; j++)
                {
                    if (dijkstraMatrix[0, i] == dijkstraMatrix[i, j] && i != j)
                    {
                        previousNode[i] = j;
                        break;

                    }
                }
            }

            for (int i = 0; i < matrixSize; i++)
            {
                Console.WriteLine("previous node of " + i + " is " + previousNode[i]);
            }
            Console.WriteLine();

            for (int i = 0; i < shortestDistance.Length; i++)
            {
                Console.WriteLine($"Shortest distance to {i} is {shortestDistance[i]}");
            }
        }
    }
}