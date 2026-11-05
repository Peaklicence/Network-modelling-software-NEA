using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class AdjacencyListConnectionList
    {
        private Node rootNode;
        private Node[] nodesConnectedTo;
        private double[] connectionWeights;
        private Random random = new Random();

        public AdjacencyListConnectionList(Node rootNode)
        {
            this.rootNode = rootNode;
            nodesConnectedTo = new Node[0];
            connectionWeights = new double[0];
        }

        public void AddConnectionToList(Node newNode, double newWeight)
        {
            
            ResizeArrays(1);
            int nodeID = newNode.GetID();
            int position = nodesConnectedTo.Length - 1;
            if (nodesConnectedTo.Length > 1)
            {
                for (int i = nodesConnectedTo.Length - 2; i > -1; i--)
                {
                    int previousNodeID = nodesConnectedTo[i].GetID();
                    if (nodeID < previousNodeID)
                    {
                        position = i;
                        break;
                    }
                }
                for (int i = nodesConnectedTo.Length - 1; i > position; i--)
                {
                    nodesConnectedTo[i] = nodesConnectedTo[i - 1];
                    connectionWeights[i] = connectionWeights[i - 1];
                }
            }
            nodesConnectedTo[position] = newNode;
            connectionWeights[position] = newWeight;

            /* currently not working
            if (nodesConnectedTo.Length > 1)
            {
                var sortedConnections = QuickSort(nodesConnectedTo, connectionWeights, 0, nodesConnectedTo.Length);
            }
            */
        }  
        
        public void RemoveConnection(Node nodeToRemove)
        {
            int position = 0;
            for (int i = 0; i < nodesConnectedTo.Length; i++)
            {
                if (nodesConnectedTo[i] == nodeToRemove)
                {
                    position = i;
                }
            }
            for (int i = position; i < nodesConnectedTo.Length - 1; i++)
            {
                nodesConnectedTo[i] = nodesConnectedTo[i + 1];
                connectionWeights[i] = connectionWeights[i + 1];
            }
            ResizeArrays(-1);
        }
        private void ResizeArrays(int change)
        {
            Array.Resize(ref nodesConnectedTo, nodesConnectedTo.Length + change);
            Array.Resize(ref connectionWeights, connectionWeights.Length + change);
        }
        public Node GetRootNode()
        {
            return this.rootNode;
        }
        public Node[] GetConnectedNodes()
        {
            return this.nodesConnectedTo;
        }
        public double[] GetConnectionWeights()
        {
            return this.connectionWeights;
        }

        private (Node[], double[]) QuickSort(Node[] nodes, double[] connectionWeights, int start, int end)
        {
            int length = end - start;
            if (length > 0)
            {
                Node[] mergedNodes = new Node[length];
                double[] mergedWeights = new double[length];
                int pivot = start + random.Next(end - start);

                Node pivotNode = nodes[pivot];
                double pivotWeight = connectionWeights[pivot];
                // inserson sort on pivot
                for (int i = end - 1; i > start - 1; i--)
                {
                    if (pivotNode.GetID() < nodes[i].GetID())
                    {
                        pivot = i;
                        break;
                    }
                }

                var splitArrays1 = QuickSort(nodes, connectionWeights, start, pivot - 1);
                var splitArrays2 = QuickSort(nodes, connectionWeights, pivot + 1, end);

                for (int i = 0; i < pivot; i++)
                {
                    mergedNodes[i] = splitArrays1.Item1[i];
                    mergedWeights[i] = splitArrays1.Item2[i];
                }
                mergedNodes[pivot] = nodes[pivot];
                mergedWeights[pivot] = connectionWeights[pivot];
                for (int i = pivot + 1; i < end; i++)
                {
                    mergedNodes[i] = splitArrays2.Item1[i];
                    mergedWeights[i] = splitArrays2.Item2[i];
                }
                return (mergedNodes, mergedWeights);
            }
            Node[] returnOneNode = new Node[1];
            double[] returnOneWeight = new double[1];
            returnOneNode[0] = nodes[start];
            returnOneWeight[0] = connectionWeights[start];
            return (returnOneNode, returnOneWeight);
        }
    }
}
