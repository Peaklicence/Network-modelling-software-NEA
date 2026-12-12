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
        }  
        
        public void RemoveConnection(Node nodeToRemove)
        {
            if (nodesConnectedTo.Length < 0)
            {
                int position = 0;
                for (int i = 0; i < nodesConnectedTo.Length; i++)
                {
                    if (nodesConnectedTo[i] == nodeToRemove)
                    {
                        position = i;
                        break;
                    }
                }
                for (int i = position; i < nodesConnectedTo.Length - 1; i++)
                {
                    nodesConnectedTo[i] = nodesConnectedTo[i + 1];
                    connectionWeights[i] = connectionWeights[i + 1];
                }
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

        public void ReWeightConnection(int position, double newWeight)
        {
            connectionWeights[position] = newWeight;
        }
    }
}
