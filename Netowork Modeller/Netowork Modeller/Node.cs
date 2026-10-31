//Add inheritance for different node types

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class Node : PictureBox
    {
        private int Xposition;
        private int Yposition;
        private int[,] connectionPositions;
        private ConnectionPoint[] radialConnectionPoints;

        private int IPAddress;
        private string nodeType;
        private ListOfNodes connectedNodes;
        private ListOfConnections connections;
        private double trafficChancePerCycle;
        private int connectionPoints;

        private Node[] nodesInNetwork;
        private Node[] previousNodes;
        private double[] distances;

        public Node(int IPaddress, string nodeType, int xPos, int yPos)
        {
            this.IPAddress = IPaddress;
            switch (nodeType)
            {
                case "server": SetToServer(); break;
                case "router": SetToRouter(); break;
                default: SetToDefault(); break;
            }
            connectedNodes = new ListOfNodes(this.connectionPoints);
            connections = new ListOfConnections(this.connectionPoints);
            ConstructNodeImage(yPos, xPos);
            this.connectionPositions = new int[2, connectionPoints];
            ConstructRadialConnections();
            radialConnectionPoints = new ConnectionPoint[connectionPoints];
            nodesInNetwork = new Node[1];
            previousNodes = new Node[1];
            distances = new double[1];
        }
        private void SetToDefault()
        {
            this.nodeType = "default";
            this.trafficChancePerCycle = 0.1;
            this.connectionPoints = 2;
        }
        private void SetToServer()
        {
            this.nodeType = "server";
            this.trafficChancePerCycle = 0.5;
            this.connectionPoints = 4;
        }
        private void SetToRouter()
        {
            this.nodeType = "router";
            this.trafficChancePerCycle = 0;
            this.connectionPoints = 8;
        }

        public int GetIP()
        {
            return this.IPAddress;
        }

        public string GetIPAsString()
        {
            string IPAsString = Convert.ToString(this.IPAddress);
            return IPAsString;
        }

        public string GetNodeType()
        {
            string nodeType = this.nodeType;
            return nodeType;
        }

        public void AddConnection(Node connectedNode, Connection connection, int radialConnectionPoint)
        {
            connectedNodes.AddNode(connectedNode, radialConnectionPoint);
            connections.AddConnection(connection, radialConnectionPoint);
        }

        public void RemoveConnection(Node removingNode, Connection removingConnection)
        {
            connectedNodes.RemoveNode(removingNode);
            connections.RemoveConnection(removingConnection);
        }

        public Node[] GetConnections()
        {
            return connectedNodes.GetNodes();
        }

        private void ConstructNodeImage(int xPos, int yPos)
        {
            this.Yposition = yPos;
            this.Xposition = xPos;
            this.Height = 100;
            this.Width = 100;
            this.Top = this.Xposition - 50;
            this.Left = this.Yposition - 82;
            this.BorderStyle = BorderStyle.FixedSingle;
            // Set image
        }

        public int GetXPos()
        {
            return this.Xposition;
        }
        public int GetYPos()
        {
            return this.Yposition;
        }

        public void SetXPos(int xPos)
        {
            this.Xposition = xPos;
        }
        public void SetYPos(int yPos)
        {
            this.Yposition = yPos;
        }

        private void ConstructRadialConnections()
        {
            double seperationAngle = (2 * (Math.PI)) / this.connectionPoints;
            for (int i = 0; i < this.connectionPoints; i++)
            {
                int xOffset = 50;
                int yOffset = 50;
                double currentAngle = i * seperationAngle;
                xOffset += Convert.ToInt32(100 * (Math.Sin(currentAngle)));
                yOffset += Convert.ToInt32(100 * (Math.Cos(currentAngle)));
                connectionPositions[0, i] = xOffset;
                connectionPositions[1, i] = yOffset;
                //Debug.WriteLine($"X offset: {xOffset}, Y offset: {yOffset}");
            }
        }

        public int[,] GetRadialConnections()
        {
            return connectionPositions;
        }

        public ConnectionPoint[] GetRadialConnectionPoints()
        {
            return this.radialConnectionPoints;
        }
        public void AddRadialConnectionPoint(ConnectionPoint connectionPoint, int index)
        {
            radialConnectionPoints[index] = connectionPoint;
        }

        public Connection[] GetListOfConnections()
        {
            return this.connections.GetConnections();
        }

        public void RemoveAllConnectionsForDeletion()
        {
            connections.RemoveAllConnectionsForDeletion();
        }
<<<<<<< HEAD

        public void PerformDijkstrasAlgorithm(AdjacencyListConnectionList[] adjacencyList)
        {
            int numberOfNodes = adjacencyList.Length;
            Node[] nodesInNetwork = new Node[numberOfNodes];
            double[] distances = new double[numberOfNodes];
            Node[] previousNode = new Node[numberOfNodes];
            Node[] unvisitedNodes = new Node[numberOfNodes];
            for (int i = 0; i < numberOfNodes; i++)
            {
                previousNode[i] = null;
                if (adjacencyList[i].GetRootNode() == this)
                {
                    distances[i] = 0;
                    previousNode[i] = this;
                }
                else
                {
                    distances[i] = -1;
                }
                unvisitedNodes[i] = adjacencyList[i].GetRootNode();
                nodesInNetwork[i] = adjacencyList[i].GetRootNode();
            }
            while (unvisitedNodes.Length > 0)
            {
                int minDistIndex = -1;
                double minDist = double.MaxValue;
                double alternatePath;
                for (int i = 0; i < unvisitedNodes.Length; i++)
                {
                    if (distances[i] < minDist && distances[i] != -1)
                    {
                        minDistIndex = i;
                        minDist = distances[i];
                    }
                }
                if (minDistIndex == -1)
                {
                    // No more connected nodes to traverse
                    Array.Resize(ref unvisitedNodes, 0);
                }
                else
                {
                    for (int i = minDistIndex; i < unvisitedNodes.Length - 1; i++)
                    {
                        /*
                        Debug.WriteLine($"Index used: {i}");
                        Debug.WriteLine($"Length of array: {unvisitedNodes.Length}");
                        */
                        unvisitedNodes[i] = unvisitedNodes[i + 1];
                    }
                    Array.Resize(ref unvisitedNodes, unvisitedNodes.Length - 1);

                    double[] neighbourDistnaces = adjacencyList[minDistIndex].GetConnectionWeights();
                    Node[] neighbourNodes = adjacencyList[minDistIndex].GetConnectedNodes();
                    for (int i = 0; i < neighbourNodes.Length; i++)
                    {
                        // Add the distanes to neighbour nodes
                        alternatePath = distances[minDistIndex] + neighbourDistnaces[i];
                        if (alternatePath < distances[i])
                        {
                            distances[i] = alternatePath;
                            previousNode[i] = previousNode[minDistIndex];
                        }
                        
                    }
                }
            }
            this.nodesInNetwork = nodesInNetwork;
            this.previousNodes = previousNode;
            this.distances = distances;

            OutputDijkstra();
        }

        private void OutputDijkstra()
        {
            string outputDistances = "";
            for (int i = 0; i < nodesInNetwork.Length; i++)
            {
                if (distances[i] == -1)
                {
                    outputDistances += "NULL, ";
                }
                else
                {
                    outputDistances += Convert.ToString(this.distances[i]) + ", ";
                }
            }
            Debug.WriteLine($"Node {Convert.ToString(this.IPAddress)} connections: {outputDistances}");
            string outputPreviousNodes = "";
            for (int i = 0; i < nodesInNetwork.Length; i++)
            {
                if (previousNodes[i] == null)
                {
                    outputPreviousNodes += "NULL, ";
                }
                else
                {
                    outputPreviousNodes += this.previousNodes[i].GetIPAsString() + ", ";
                }
            }
            Debug.WriteLine($"Node {Convert.ToString(this.IPAddress)} connections: {outputPreviousNodes}");
        }
=======
>>>>>>> f932bc37b675d51228480cb198af2c1c7630f91d
    }
}

