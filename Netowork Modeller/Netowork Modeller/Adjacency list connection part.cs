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

        public AdjacencyListConnectionList(Node rootNode)
        {
            this.rootNode = rootNode;
            nodesConnectedTo = new Node[0];
            connectionWeights = new double[0];
        }

        public void AddConnectionToList(Node newNode, double newWeight)
        {
            ResizeArrays(1);
            int position = nodesConnectedTo.Length - 1;
            nodesConnectedTo[position] = newNode;
            connectionWeights[position] = newWeight;
            if (nodesConnectedTo.Length > 1)
            {
               // MergeSortSplit(nodesConnectedTo, connectionWeights, 0, nodesConnectedTo.Length);
               // Needs fixing
            }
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

        private void MergeSortSplit(Node[] nodeList, double[] weightList, int left, int right)
        {
            if (left < right)
            {
                int middle = (left + right) / 2;

                MergeSortSplit(nodeList, weightList, left, middle);
                MergeSortSplit(nodeList, weightList, middle + 1, right);

                MergeSplitLists(nodeList, weightList, left, middle, right);
            }
        }

        private void MergeSplitLists(Node[] nodeList, double[] weightList, int left, int middle, int right)
        {
            int lengthOfLeftArray = middle - left + 1;
            int lengthOfRightArray = right - middle;
            Node[] nodesLeft = new Node[lengthOfLeftArray];
            double[] weightsLeft = new double[lengthOfLeftArray];
            Node[] nodesRight = new Node[lengthOfRightArray];
            double[] weightsRight = new double[lengthOfRightArray];

            int leftArrayIndex = 0;
            int rightArrayIndex = 0;
            int mergePosition = 0;

            for (int i = 0; i < nodesLeft.Length; i++)
            {
                Debug.WriteLine($"index: {i}");
                Debug.WriteLine($"nodesLeft length: {nodesLeft.Length}");
                Debug.WriteLine($"index + left: {i + left}");
                Debug.WriteLine($"nodeList length: {nodeList.Length}");
                nodesLeft[i] = nodeList[i + left];
                weightsLeft[i] = weightList[i + left];
            }
            for (int i = 0; i < nodesRight.Length; i++)
            {
                Debug.WriteLine($"index: {i}");
                Debug.WriteLine($"nodesRight length: {nodesRight.Length}");
                Debug.WriteLine($"index + middle + 1: {i + middle + 1}");
                Debug.WriteLine($"nodeList length: {nodeList.Length}");
                nodesRight[i] = nodeList[i + middle + 1];
                weightsRight[i] = weightList[i + middle + 1];
            }

            while (leftArrayIndex < nodesLeft.Length && rightArrayIndex < nodesRight.Length)
            {
                mergePosition++;
                if (nodesLeft[leftArrayIndex].GetID() < nodesRight[rightArrayIndex].GetID() && leftArrayIndex < nodesLeft.Length)
                {
                    weightList[mergePosition] = weightsLeft[leftArrayIndex];
                    nodeList[mergePosition] = nodesLeft[leftArrayIndex];
                    leftArrayIndex++;
                }
                if (nodesLeft[leftArrayIndex].GetID() > nodesRight[rightArrayIndex].GetID() && rightArrayIndex < nodesRight.Length)
                {
                    weightList[mergePosition] = weightsRight[rightArrayIndex];
                    nodeList[mergePosition] = nodesRight[rightArrayIndex];
                    rightArrayIndex++;
                }
            }
            nodesConnectedTo = nodeList;
            connectionWeights = weightList;
        }
    }
}
