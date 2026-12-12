using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Netowork_Modeller
{
    internal class Network_Backend
    {
        private int nodeCurrentID = 1;
        private int connectionCurrentID = 0;

        private Node[] nodes = new Node[0];
        private Connection[] connections = new Connection[0];
        // The position of the ListOfNodes in the adjacency list corresponds to the position of the nodes in the nodes list
        private AdjacencyListConnectionList[] adjacencyList = new AdjacencyListConnectionList[0];


        public Network_Backend()
        {
        }

        public void SetNodeCurrentID(int newCurretID)
        {
            nodeCurrentID = newCurretID;
        }

        public void SetConnectionCurrentID(int newCurrentID)
        {
            connectionCurrentID = newCurrentID;
        }

        public Node AddNode(string nodeType, int xPos, int yPos)
        {
            Node newNode = new Node(this.nodeCurrentID, nodeType, xPos, yPos);
            Array.Resize(ref nodes, nodes.Length + 1);
            this.nodes[nodes.Length - 1] = newNode;
            AddNodeToAdjacencyList(newNode);
            this.nodeCurrentID++;
            return newNode;
        }
        public void RemoveNode(Node nodeToRemove)
        {
            Connection[] connectionsToRemove = nodeToRemove.GetListOfConnections();
            for (int i = 0; i < connectionsToRemove.Length; i++)
            {
                Connection connectionToRemove = connectionsToRemove[i];
                if (connectionToRemove != null)
                {
                    Node[] connectionEnds = connectionToRemove.GetConnectionEnds();
                    if (connectionEnds[0] == nodeToRemove)
                    {
                        RemoveConnectionFromNodeInAdjacencyList(connectionEnds[1], connectionEnds[0]);
                    }
                    else if (connectionEnds[1] == nodeToRemove)
                    {
                        RemoveConnectionFromNodeInAdjacencyList(connectionEnds[0], connectionEnds[1]);
                    }
                    RemoveConnection(connectionToRemove);
                }
            }
            int index = 0;
            for (int i = 0; i < nodes.Length; i++)
            {
                if (nodes[i] == nodeToRemove)
                {
                    index = i;
                    break;
                }
            }
            for (int i = index; i < nodes.Length - 1; i++)
            {
                nodes[i] = nodes[i + 1];
            }
            Array.Resize(ref nodes, nodes.Length - 1);
            RemoveNodeFromAdjacencyList(index);
        }

        public void ClearNetwork()
        {
            for (int i = nodes.Length - 1; i >= 0; i--)
            {
                Node nodeToRemove = nodes[i];
                RemoveNode(nodeToRemove);
                ConnectionPoint[] connectionPointsToRemove = nodeToRemove.GetRadialConnectionPoints();
                for (int j = 0; j < connectionPointsToRemove.Length; j++)
                {
                    connectionPointsToRemove[j].Dispose();
                }
                nodeToRemove.Dispose();
            }
        }

        public void AddConnection(Node node1, Node node2, int node1ConnectionPosition, int node2ConnectionPosition)
        {
            this.connectionCurrentID++;
            ConnectionPoint startEnd = node1.GetRadialConnectionPoints()[node1ConnectionPosition];
            ConnectionPoint endEnd = node2.GetRadialConnectionPoints()[node2ConnectionPosition];
            Connection newConnection = new Connection(connectionCurrentID, [node1, node2], [startEnd, endEnd]);
            Array.Resize(ref connections, connections.Length + 1);
            connections[connections.Length - 1] = newConnection;
            node1.AddConnection(node2, newConnection, node1ConnectionPosition);
            node2.AddConnection(node1, newConnection, node2ConnectionPosition);
            AddConnectionToAdjacencyList(newConnection);
        }
        public void RemoveConnection(Connection connectionToRemove)
        {
            if (connectionToRemove.CheckIfRelaying() != null)
            {
                connectionToRemove.CheckIfRelaying().TerminatePackage();
            }
            connectionToRemove.MakeDeleted();
            Node[] connectionEnds = connectionToRemove.GetConnectionEnds();
            connectionEnds[0].RemoveConnection(connectionEnds[1], connectionToRemove);
            connectionEnds[1].RemoveConnection(connectionEnds[0], connectionToRemove);
            int index = 0;
            for (int i = 0; i < connections.Length; i++)
            {
                if (connections[i] == connectionToRemove)
                {
                    index = i;
                    break;
                }
            }
            for (int i = index; i < connections.Length - 1; i++)
            {
                connections[i] = connections[i + 1];
            }
            Array.Resize(ref connections, connections.Length - 1);
            RemoveConnectionFromAdjacencyList(connectionToRemove);
        }

        private void AddNodeToAdjacencyList(Node newNode)
        {
            Array.Resize(ref adjacencyList, adjacencyList.Length + 1);
            adjacencyList[adjacencyList.Length - 1] = new AdjacencyListConnectionList(newNode);
            PerformDijkstraForAllNodes();
        }
        private void RemoveNodeFromAdjacencyList(int nodePosition)
        {
            // Node should be in the same palce for both the list of nodes in the network and the position in the adjacency list
            for (int i = nodePosition; i < adjacencyList.Length - 1; i++)
            {
                adjacencyList[i] = adjacencyList[i + 1];
            }
            Array.Resize(ref adjacencyList, adjacencyList.Length - 1);
            PerformDijkstraForAllNodes();
        }
        private void AddConnectionToAdjacencyList(Connection newConnection)
        {
            Node[] nodes = newConnection.GetConnectionEnds();
            double weight = newConnection.GetWeight();
            AddConnectionToNodeInAdjacencyList(nodes[0], nodes[1], weight);
            AddConnectionToNodeInAdjacencyList(nodes[1], nodes[0], weight);
            PerformDijkstraForAllNodes();
        }
        private void AddConnectionToNodeInAdjacencyList(Node node, Node nodeToAdd, double weight)
        {
            for (int i = 0; i < adjacencyList.Length; i++)
            {
                if (adjacencyList[i].GetRootNode() == node)
                {
                    adjacencyList[i].AddConnectionToList(nodeToAdd, weight);
                    break;
                }
            }
        }
        private void RemoveConnectionFromAdjacencyList(Connection connectionToRemove)
        {
            Node[] nodes = connectionToRemove.GetConnectionEnds();
            RemoveConnectionFromNodeInAdjacencyList(nodes[0], nodes[1]);
            RemoveConnectionFromNodeInAdjacencyList(nodes[1], nodes[0]);
            PerformDijkstraForAllNodes();
        }
        private void RemoveConnectionFromNodeInAdjacencyList(Node node, Node nodeToRemove)
        {
            int index = 0;
            for (int i = 0; i < adjacencyList.Length; i++)
            {
                if (adjacencyList[i].GetRootNode() == node)
                {
                    index = i;
                    break;
                }
            }
            adjacencyList[index].RemoveConnection(nodeToRemove);
        }

        public void ReWeightConnectionInAdjacencyList(Connection connection)
        {
            double newWeight = connection.GetWeight();
            int nodeNumber = 0;
            Node[] nodes = connection.GetConnectionEnds();
            int index = 0;
            int position = 0;
            for (int i = 0; i < adjacencyList.Length; i++)
            {
                if (adjacencyList[i].GetRootNode() == nodes[0])
                {
                    Node[] nodesConnectedTo = adjacencyList[i].GetConnectedNodes();
                    for (int j = 0; j < nodesConnectedTo.Length; j++)
                    {
                        if (nodesConnectedTo[j] == nodes[1])
                        {
                            position = j;
                            break;
                        }
                    }
                    nodeNumber = 0;
                    index = i;
                    break;
                }
                else if (adjacencyList[i].GetRootNode() == nodes[1])
                {
                    Node[] nodesConnectedTo = adjacencyList[i].GetConnectedNodes();
                    for (int j = 0; j < nodesConnectedTo.Length; j++)
                    {
                        if (nodesConnectedTo[j] == nodes[0])
                        {
                            position = j;
                            break;
                        }
                    }
                    nodeNumber = 1;
                    index = i;
                    break;
                }
            }
            adjacencyList[index].ReWeightConnection(position, newWeight);
            for (int i = 0; i < adjacencyList.Length; i++)
            {
                if (adjacencyList[i].GetRootNode() == nodes[0] && nodeNumber == 1)
                {
                    Node[] nodesConnectedTo = adjacencyList[i].GetConnectedNodes();
                    for (int j = 0; j < nodesConnectedTo.Length; j++)
                    {
                        if (nodesConnectedTo[j] == nodes[1])
                        {
                            position = j;
                            break;
                        }
                    }
                    nodeNumber = 0;
                    index = i;
                    break;
                }
                else if (adjacencyList[i].GetRootNode() == nodes[1] && nodeNumber == 0)
                {
                    Node[] nodesConnectedTo = adjacencyList[i].GetConnectedNodes();
                    for (int j = 0; j < nodesConnectedTo.Length; j++)
                    {
                        if (nodesConnectedTo[j] == nodes[0])
                        {
                            position = j;
                            break;
                        }
                    }
                    nodeNumber = 1;
                    index = i;
                    break;
                }
            }
            adjacencyList[index].ReWeightConnection(position, newWeight);
        }

        public Node FindNode(string id)
        {
            for (int i = 0; i < nodes.Length; ++i)
            {
                if (nodes[i].GetIDAsString() == id)
                {
                    return nodes[i];
                }
            }
            //Debug.WriteLine("returning null");
            return null;
        }

        public Connection[] GetConnections()
        {
            return this.connections;
        }

        public AdjacencyListConnectionList[] GetAdjacencyList()
        {
            return adjacencyList;
        }

        public void PerformDijkstraForAllNodes()
        {
            OutputAdjacencyList();
            for (int i = 0; i < nodes.Length; i++)
            {
                nodes[i].PerformDijkstrasAlgorithm(adjacencyList);
            }
        }

        private void OutputAdjacencyList()
        {
            for (int i = 0; i < adjacencyList.Length; i++)
            {
                string output = "Node: ";
                output += adjacencyList[i].GetRootNode().GetIDAsString() + ": ";
                for (int j = 0; j < adjacencyList[i].GetConnectedNodes().Length; j++)
                {
                    output += $"{adjacencyList[i].GetConnectedNodes()[j].GetIDAsString()}, {Convert.ToString(adjacencyList[i].GetConnectionWeights()[j])};  ";
                }
                Debug.WriteLine(output);
            }
        }

        public Node[] GetNodes()
        {
            return this.nodes;
        }

        public string GetFileWriteStructure()
        {
            string nodesWrite = "";
            for (int i = 0; i < this.nodes.Length; i++)
            {
                Node currentNode = nodes[i];
                nodesWrite += "node:";
                nodesWrite += currentNode.GetIDAsString() + ",";
                nodesWrite += currentNode.GetNodeType() + ",";
                nodesWrite += Convert.ToString(currentNode.GetXPos()+50) + ",";
                nodesWrite += Convert.ToString(currentNode.GetYPos()+50) + "\n";
            }
            Debug.WriteLine(nodesWrite);
            string connectionsWrite = "";
            for (int i = 0; i < connections.Length; i++)
            {
                Connection currentConnection = connections[i];
                connectionsWrite += "connection:";
                connectionsWrite += Convert.ToString(currentConnection.GetConnectionID()) + ",";
                Node[] connectionEnds = currentConnection.GetConnectionEnds();
                connectionsWrite += connectionEnds[0].GetIDAsString() + ",";
                connectionsWrite += connectionEnds[1].GetIDAsString() + ",";
                ConnectionPoint[] connectionPoints = currentConnection.GetConnectionPoints();
                connectionsWrite += Convert.ToString(connectionPoints[0].GetRotationalIndex()) + ",";
                connectionsWrite += Convert.ToString(connectionPoints[1].GetRotationalIndex()) + "\n";
            }
            Debug.WriteLine(connectionsWrite);
            string wholeFileWrite = nodesWrite + connectionsWrite;
            return wholeFileWrite;
        }


        public Connection[] PerformPrimsAlgorithm(Connection[] minimumSpanningTreeConnections, Node[] currentlyUsedNodes, bool[] visited)
        {
            if (nodes.Length > 1)
            {
                int rootNodeIndex = -1;
                for (int i = 0; i < nodes.Length; i++)
                {
                    if (!visited[i])
                    {
                        rootNodeIndex = i;
                        break;
                    }
                }
                if (rootNodeIndex != -1)
                {
                    visited[rootNodeIndex] = true;
                    Array.Resize(ref currentlyUsedNodes, 1);
                    currentlyUsedNodes[0] = nodes[rootNodeIndex];
                    for (int i = 0; i < nodes.Length; i++)
                    {
                        //Debug.WriteLine($"Looping through nodes");
                        Connection nextConnection = null;
                        Node nextNode = null;
                        double shortestConnection = double.MaxValue;
                        for (int j = 0; j < currentlyUsedNodes.Length; j++)
                        {
                            //Debug.WriteLine($"Looping through currently used nodes");
                            Node[] nodesConnectedToCurrentNode = currentlyUsedNodes[j].GetConnectedNodes();
                            Connection[] connectionsFromCurrentNode = currentlyUsedNodes[j].GetListOfConnections();
                            for (int k = 0; k < nodesConnectedToCurrentNode.Length; k++)
                            {
                                //Debug.WriteLine($"Looping through connections to currently checked node");
                                if (nodesConnectedToCurrentNode[k] != null)
                                {
                                    bool nodeIsNew = true;
                                    for (int l = 0; l < currentlyUsedNodes.Length; l++)
                                    {
                                        //Debug.WriteLine($"Checking if next node is already in the network");
                                        if (nodesConnectedToCurrentNode[k] == currentlyUsedNodes[l])
                                        {
                                            nodeIsNew = false;
                                            //Debug.WriteLine($"Next node is in the network");
                                            break;
                                        }
                                    }
                                    if (nodeIsNew && connectionsFromCurrentNode[k].GetWeight() < shortestConnection)
                                    {
                                        //Debug.WriteLine($"Old shortestConnection: {shortestConnection}");
                                        shortestConnection = connectionsFromCurrentNode[k].GetWeight();
                                        //Debug.WriteLine($"New shortest connection: {shortestConnection}");
                                        nextConnection = connectionsFromCurrentNode[k];
                                        nextNode = nodesConnectedToCurrentNode[k];

                                    }
                                }
                            }
                        }
                        if (nextConnection != null && nextNode != null)
                        {
                            Array.Resize(ref currentlyUsedNodes, currentlyUsedNodes.Length + 1);
                            Array.Resize(ref minimumSpanningTreeConnections, minimumSpanningTreeConnections.Length + 1);
                            currentlyUsedNodes[currentlyUsedNodes.Length - 1] = nextNode;
                            minimumSpanningTreeConnections[minimumSpanningTreeConnections.Length - 1] = nextConnection;
                            for (int j = 0; j < nodes.Length; j++)
                            {
                                if (nodes[i].GetID() == nextNode.GetID())
                                {
                                    visited[j] = true;
                                    break;
                                }
                            }
                        }
                    }
                    /*
                    Debug.WriteLine($"Number of nodes in tree: {currentlyUsedNodes.Length}");
                    Debug.WriteLine($"Number of connections in tree: {minimumSpanningTreeConnections.Length}");
                    for (int i = 0; i < minimumSpanningTreeConnections.Length; i++)
                    {
                        string output = "";
                        output += "Weight: " + Convert.ToString(minimumSpanningTreeConnections[i].GetWeight());
                        output += ", Node 1: " + Convert.ToString(minimumSpanningTreeConnections[i].GetConnectionEnds()[0].GetID());
                        output += ", Node 2: " + Convert.ToString(minimumSpanningTreeConnections[i].GetConnectionEnds()[1].GetID());
                        Debug.WriteLine(output);
                    }
                    */
                    if (currentlyUsedNodes.Length < nodes.Length)
                    {
                        var arraysToAdd = PerformPrimsAlgorithm(minimumSpanningTreeConnections, currentlyUsedNodes, visited);
                        minimumSpanningTreeConnections = arraysToAdd;
                    }
                }
            }
            return (minimumSpanningTreeConnections);
        }

    }
}
