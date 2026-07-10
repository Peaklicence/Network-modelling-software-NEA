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
                    if (matrix[i, j] == -1)
                    { output += ($"{matrix[i, j]} "); }
                    else { output += ($" {matrix[i, j]} "); }
                }
                Console.WriteLine(output);
            }
        }


        static void Dijkstra(int[,] matrix, int source)
        {
            int matrixSize = matrix.GetLength(0);
            int[] previousNode = new int[matrixSize];
            int[] dist = new int[matrixSize];
            bool[] nodeVisited = new bool[matrixSize];


            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                previousNode[i] = -1;
                dist[i] = int.MaxValue;
                nodeVisited[i] = false;
            }
            dist[source] = 0;

            int remainingNodes = nodeVisited.GetLength(0);
            Console.WriteLine(remainingNodes);
            while (remainingNodes > 0)
            {
                int u = int.MaxValue;
                int uIndex = -1;
                Console.WriteLine("#");
                for (int i = 0; i < nodeVisited.GetLength(0); i++)
                {
                    if (dist[i] < u && dist[i] > -1 && !nodeVisited[i])
                    {
                        u = dist[i];
                        uIndex = i;
                        Console.WriteLine("u " + u);
                        Console.WriteLine("u index " + uIndex);
                    }
                    //Console.WriteLine("Visited search " + i);
                }
                Console.WriteLine("Final u index " + uIndex);
                if (uIndex == -1)
                { Console.WriteLine("Graph cannot be fully traversed"); System.Environment.Exit(0); }
                nodeVisited[uIndex] = true;
                remainingNodes--;
                int alt = int.MaxValue;

                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    if (!nodeVisited[i])
                    {
                        alt = dist[uIndex] + matrix[uIndex, i];
                        if (alt < dist[i] && alt > 0)
                        {
                            dist[i] = alt;
                            previousNode[i] = uIndex;
                            Console.WriteLine("alt " + alt);
                            Console.WriteLine("dist " + i + " " + dist[i]);
                        }
                    }
                }
            }

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                Console.WriteLine("distance to " + i + " is " + dist[i]);
                Console.WriteLine("prev " + i + " is " + previousNode[i]);
            }

            Console.WriteLine();
            int[] shortestDistance = ShortestDistances(dist, previousNode, matrix);
            for (int i = 0; i < shortestDistance.GetLength(0); i++)
            {
                Console.WriteLine($"The shortest distance to node {i} is {shortestDistance[i]}");
            }
        }

        static int[] ShortestDistances(int[] distances, int[] previousNodes, int[,] matrix)
        {
            for (int i = 0; i < distances.GetLength(0); i++)
            {
                //Console.WriteLine($"Distance {i} = {distances[i]}");
            }
            int[] shortestDistance = new int[distances.GetLength(0)];
            for (int i = 0; i < shortestDistance.GetLength(0); i++)
            {
                shortestDistance[i] = distances[i];
            }

            for (int i = 0; i < distances.GetLength(0); i++)
            {
                int previousNode = previousNodes[i];
                while (previousNode != -1)
                {
                    shortestDistance[i] += distances[previousNode];
                    //Console.WriteLine("mat" + matrix[i,previousNode]);
                    //Console.WriteLine("dist " + distances[previousNode]);
                    //Console.WriteLine("prev " + previousNode);
                    //Console.WriteLine("sd" + shortestDistance[i]);
                    previousNode = previousNodes[previousNode];
                }
                //Console.WriteLine();

            }
            return shortestDistance;
        }
    }
}