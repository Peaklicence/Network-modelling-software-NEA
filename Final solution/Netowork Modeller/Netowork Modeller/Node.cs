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

        private int nodeID;
        private string nodeType;
        private ListOfNodes connectedNodes;
        private ListOfConnections connections;
        private double trafficChancePerCycle;
        private int connectionPoints;

        private Node[] nodesInNetwork;
        private Node[] previousNodes;
        private double[] distances;
        private bool[] nodeIsConnected;

        private Random random = new Random();

        public Node(int IPaddress, string nodeType, int xPos, int yPos)
        {
            this.nodeID = IPaddress;
            switch (nodeType)
            {
                case "server": SetToServer(); break;
                case "router": SetToRouter(); break;
                default: SetToDefault(); break;
            }
            connectedNodes = new ListOfNodes(this.connectionPoints);
            connections = new ListOfConnections(this.connectionPoints);
            ConstructNodeImage(xPos, yPos);
            this.connectionPositions = new int[2, connectionPoints];
            ConstructRadialConnections();
            radialConnectionPoints = new ConnectionPoint[connectionPoints];
            nodesInNetwork = new Node[1];
            previousNodes = new Node[1];
            distances = new double[1];
            nodeIsConnected = new bool[1];
        }
        private void SetToDefault()
        {
            this.nodeType = "default";
            this.trafficChancePerCycle = 0.1;
            this.connectionPoints = 2;
            this.Image = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Network images", "Node image.bmp"));
        }
        private void SetToServer()
        {
            this.nodeType = "server";
            this.trafficChancePerCycle = 0.5;
            this.connectionPoints = 4;
            this.Image = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Network images", "Server image.bmp"));
        }
        private void SetToRouter()
        {
            this.nodeType = "router";
            this.trafficChancePerCycle = 0;
            this.connectionPoints = 8;
            this.Image = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Network images", "Router image.bmp"));
        }

        public int GetID()
        {
            return this.nodeID;
        }

        public string GetIDAsString()
        {
            string IPAsString = Convert.ToString(this.nodeID);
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

        public Node[] GetConnectedNodes()
        {
            return connectedNodes.GetNodes();
        }

        private void ConstructNodeImage(int xPos, int yPos)
        {
            this.Yposition = yPos;
            this.Xposition = xPos;
            this.Height = 100;
            this.Width = 100;
            this.Left = this.Xposition - 50;
            this.Top = this.Yposition - 50;
            this.BorderStyle = BorderStyle.FixedSingle;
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

        public void PerformDijkstrasAlgorithm(AdjacencyListConnectionList[] adjacencyList)
        {
            //Debug.WriteLine($"Perfroming dijkstra");
            int numberOfNodes = adjacencyList.Length;
            Node[] nodesInNetwork = new Node[numberOfNodes];
            double[] distances = new double[numberOfNodes];
            Node[] previousNode = new Node[numberOfNodes];
            Node[] unvisitedNodes = new Node[numberOfNodes];
            bool[] visited = new bool[numberOfNodes];
            for (int i = 0; i < numberOfNodes; i++)
            {
                //Debug.WriteLine($"Setup loop");
                previousNode[i] = null;
                if (adjacencyList[i].GetRootNode() == this)
                {
                    distances[i] = 0;
                }
                else
                {
                    distances[i] = -1;
                }
                previousNode[i] = null;
                unvisitedNodes[i] = adjacencyList[i].GetRootNode();
                nodesInNetwork[i] = adjacencyList[i].GetRootNode();
            }

            while (unvisitedNodes.Length > 0)
            {
                //Debug.WriteLine($"Unvisited nodes length: {unvisitedNodes.Length}");
                //Debug.WriteLine($"Going through unvisited nodes");
                int minDistIndex = -1;
                double minDist = double.MaxValue;
                double alternatePath;
                for (int i = 0; i < numberOfNodes; i++)
                {
                    //Debug.WriteLine($"Finding minimum distance");
                    if (distances[i] < minDist && !visited[i] && distances[i] != -1)
                    {
                        minDistIndex = i;
                        minDist = distances[i];
                    }
                }
                if (minDistIndex == -1)
                {
                    //Debug.WriteLine($"No more nodes to traverse");
                    // No more connected nodes to traverse
                    Array.Resize(ref unvisitedNodes, 0);
                }
                else
                {
                    visited[minDistIndex] = true;
                    for (int i = minDistIndex; i < unvisitedNodes.Length - 1; i++)
                    {

                        //Debug.WriteLine($"Index used: {i}");
                        //Debug.WriteLine($"Length of array: {unvisitedNodes.Length}");

                        unvisitedNodes[i] = unvisitedNodes[i + 1];
                    }
                    Array.Resize(ref unvisitedNodes, unvisitedNodes.Length - 1);

                    double[] neighbourDistances = adjacencyList[minDistIndex].GetConnectionWeights();
                    Node[] neighbourNodes = adjacencyList[minDistIndex].GetConnectedNodes();
                    for (int i = 0; i < neighbourNodes.Length; i++)
                    {
                        bool addedNewNode = false;
                        for (int j = 0; j < numberOfNodes; j++)
                        {
                            if (neighbourNodes[i] == nodesInNetwork[j] && distances[j] == -1)
                            {
                                previousNode[j] = nodesInNetwork[minDistIndex];
                                distances[j] = distances[minDistIndex] + neighbourDistances[i];
                                addedNewNode = true;
                                break;
                            }
                        }
                        //Debug.WriteLine($"Added new node: {addedNewNode}");
                        if (!addedNewNode)
                        {
                            alternatePath = distances[minDistIndex] + neighbourDistances[i];
                            for (int j = 0; j < numberOfNodes; j++)
                            {
                                if (neighbourNodes[i].GetID() == nodesInNetwork[j].GetID() && previousNode[minDistIndex] != null && alternatePath < distances[j])
                                {
                                    //Debug.WriteLine($"Current distance: {distances[j]}");
                                    //Debug.WriteLine($"Alternate path: {alternatePath}");
                                    //Debug.WriteLine($"Node connected to: {nodesInNetwork[minDistIndex].GetID()}");
                                    //Debug.WriteLine($"Old previousNode: {previousNode[j].GetID()}");
                                    //Debug.WriteLine($"New previousNode: {previousNode[minDistIndex].GetID()}");
                                    // change this to put distances in the right place
                                    distances[j] = alternatePath;
                                    previousNode[j] = previousNode[minDistIndex];
                                }
                            }

                        }
                    }
                }
            }
            this.nodesInNetwork = nodesInNetwork;
            this.previousNodes = previousNode;
            this.distances = distances;
            this.nodeIsConnected = visited;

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
            Debug.WriteLine($"Node {Convert.ToString(this.nodeID)} connections: {outputDistances}");
            string outputPreviousNodes = "";
            for (int i = 0; i < nodesInNetwork.Length; i++)
            {
                if (previousNodes[i] == null)
                {
                    outputPreviousNodes += "NULL, ";
                }
                else
                {
                    outputPreviousNodes += this.previousNodes[i].GetIDAsString() + ", ";
                }
            }
            Debug.WriteLine($"Node {Convert.ToString(this.nodeID)} connections: {outputPreviousNodes}");
        }

        public DataPacket PackPacketPath()
        {
            if (trafficChancePerCycle != 0)
            {
                int isSendingPacket = random.Next(Convert.ToInt32(1 / this.trafficChancePerCycle));
                if (isSendingPacket == 0)
                {
                    DataPacket packet = new DataPacket(this);
                    bool sendingToConnectedNode = false;
                    int index = -1;
                    int whileLoopCount = 0;
                    while (!sendingToConnectedNode && whileLoopCount < 5)
                    {
                        int indexOfRecievingNode = random.Next(nodesInNetwork.Length);
                        index = indexOfRecievingNode;
                        if (nodeIsConnected[index])
                        {
                            sendingToConnectedNode = true;
                        }
                        else { whileLoopCount++; }
                    }
                    if (this.nodeID != nodesInNetwork[index].GetID() && whileLoopCount < 5)
                    {
                        int traversalLength = 0;
                        Debug.WriteLine($"Current node: {this.nodeID}");
                        Debug.WriteLine($"Recieving node: {nodesInNetwork[index].GetID()}");
                        Node previousNode = nodesInNetwork[index];
                        Node currentNode = null;
                        packet.AddNodeToTraverse(nodesInNetwork[index]);
                        while (previousNode != null)
                        {
                            Debug.WriteLine($"Previous node ID: {previousNode.GetID()}");
                            for (int i = 0; i < previousNode.GetID(); i++) // The position of a node in the list of nodes will never be greater then the nodeID
                            {
                                if (nodesInNetwork[i].GetID() == previousNode.GetID())
                                {
                                    index = i;
                                    break;
                                }
                            }
                            currentNode = previousNode;
                            previousNode = previousNodes[index];
                            Debug.WriteLine($"Index used for traversal: {index}");
                            //Debug.WriteLine($"Length of previousNodes: {previousNodes.Length}");

                            if (previousNode != null)
                            {
                                packet.AddNodeToTraverse(previousNodes[index]);
                                traversalLength++;
                                Debug.WriteLine($"Traversal length: {traversalLength}");
                                Connection nextConnectionToAdd = null;
                                Connection[] nextConnectionsToCheck = currentNode.GetListOfConnections();
                                for (int i = 0; i < nextConnectionsToCheck.Length; i++)
                                {
                                    Connection currentConnectionToCheck = nextConnectionsToCheck[i];
                                    if (currentConnectionToCheck != null)
                                    {
                                        Node[] connectionEnds = currentConnectionToCheck.GetConnectionEnds();
                                        if (connectionEnds[1].GetID() == previousNode.GetID() && connectionEnds[0].GetID() == currentNode.GetID())
                                        {
                                            nextConnectionToAdd = currentConnectionToCheck;
                                        }
                                        else if (connectionEnds[0].GetID() == previousNode.GetID() && connectionEnds[1].GetID() == currentNode.GetID())
                                        {
                                            nextConnectionToAdd = currentConnectionToCheck;
                                        }
                                    }
                                }
                                if (nextConnectionToAdd != null)
                                {
                                    packet.AddConnectionToTraversal(nextConnectionToAdd);
                                }
                            }
                        }

                        return packet;
                    }
                }
            }
            return null;
        }
    }
}
