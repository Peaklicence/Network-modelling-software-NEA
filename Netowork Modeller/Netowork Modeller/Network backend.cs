using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Netowork_Modeller
{
    internal class Network_Backend
    {
        // Change this later for better IP addresses and connection identifiers
        private int nodeCurrentID = 0;
        private int currentConnectionID = 0;

        private Node[] nodes = new Node[0];
        private Connection[] connections = new Connection[0];
        // The position of the ListOfNodes in the adjacency list corresponds to the position of the nodes in the nodes list
        private AdjacencyListConnectionList[] AdjacencyList = new AdjacencyListConnectionList[0];


        public Network_Backend()
        {
        }


        public Node AddNode(string nodeType, int xPos, int yPos)
        {
            // Change this later for better ip addresses
            this.nodeCurrentID++;
            Node newNode = new Node(this.nodeCurrentID, nodeType, xPos, yPos);
            Array.Resize(ref nodes, nodes.Length + 1);
            this.nodes[nodes.Length - 1] = newNode;
            AddNodeToAdjacencyList(newNode);
            return newNode;
        }
        public void RemoveNode(Node nodeToRemove)
        {
            // remove all connections from the node when deleted
            Connection[] connectionsToRemove = nodeToRemove.GetListOfConnections();
            for (int i = 0; i < connectionsToRemove.Length; i++)
            {
                Connection connectionToRemove = connections[i];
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

        public void AddConnection(Node node1, Node node2, int node1ConnectionPosition, int node2ConnectionPosition )
        {
            this.currentConnectionID++;
            ConnectionPoint startEnd = node1.GetRadialConnectionPoints()[node1ConnectionPosition];
            ConnectionPoint endEnd = node2.GetRadialConnectionPoints()[node2ConnectionPosition];
            Connection newConnection = new Connection(currentConnectionID, [node1, node2], [startEnd, endEnd]);
            Array.Resize(ref connections, connections.Length + 1);
            connections[connections.Length - 1] = newConnection;
            node1.AddConnection(node2, newConnection, node1ConnectionPosition);
            node2.AddConnection(node1, newConnection, node2ConnectionPosition);
            AddConnectionToAdjacencyList(newConnection);
        }
        public void RemoveConnection(Connection connectionToRemove)
        {
            // change connectionPositionInList for all connections being movved down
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

        // Might remove as won't impact the performance much
        public void GroupCluster()
        {

        }
        public void UngroupCluster()
        {

        }
        // Might remove as won't impact the performance much

        private void AddNodeToAdjacencyList(Node newNode)
        {
            Array.Resize(ref AdjacencyList, AdjacencyList.Length + 1);
            AdjacencyList[AdjacencyList.Length - 1] = new AdjacencyListConnectionList(newNode);
        }
        private void RemoveNodeFromAdjacencyList(int nodePosition)
        {
            // Node should be in the same palce for both the list of nodes in the network and the position in the adjacency list
            for (int i = nodePosition; i < AdjacencyList.Length - 1; i++)
            {
                AdjacencyList[i] = AdjacencyList[i + 1];
            }
            Array.Resize(ref AdjacencyList, AdjacencyList.Length - 1);
        }
        private void AddConnectionToAdjacencyList(Connection newConnection)
        {
            Node[] nodes = newConnection.GetConnectionEnds();
            double weight = newConnection.GetWeight();
            AddConnectionToNodeInAdjacencyList(nodes[0], weight);
            AddConnectionToNodeInAdjacencyList(nodes[1], weight);
        }
        private void AddConnectionToNodeInAdjacencyList(Node node, double weight)
        {
            for (int i = 0; i < AdjacencyList.Length; i++)
            {
                if (AdjacencyList[i].GetRootNode() == node)
                {
                    AdjacencyList[i].AddConnectionToList(node, weight);
                    break;
                }
            }
        }
        private void RemoveConnectionFromAdjacencyList(Connection connectionToRemove)
        {
            Node[] nodes = connectionToRemove.GetConnectionEnds();
            RemoveConnectionFromNodeInAdjacencyList(nodes[0], nodes[1]);
            RemoveConnectionFromNodeInAdjacencyList(nodes[1], nodes[0]);
        }
        private void RemoveConnectionFromNodeInAdjacencyList(Node node, Node nodeToRemove)
        {
            int index = 0;
            for (int i = 0; i < AdjacencyList.Length; i++)
            {
                if (AdjacencyList[i].GetRootNode() == node)
                {
                    index = i;
                    break;
                }
            }
            AdjacencyList[index].RemoveConnection(nodeToRemove);
        }

        public void DisplayNetwork()
        {

        }

        public Node FindNode(string ip)
        {
            // change to not use console
            for (int i = 0; i < nodes.Length; ++i)
            {
                if (nodes[i].GetIPAsString() == ip)
                {
                    return nodes[i];
                }
            }
            Console.WriteLine("returning null");
            return null;
        }

        public void DisplayNodes()
        {
            // change to not use console
            for (int i = 0; i < nodes.Length; i++)
            {
                Console.WriteLine($"IP: {nodes[i].GetIPAsString()}, Type: {nodes[i].GetNodeType()}");
            }
        }

        public Connection[] GetConnections()
        {
            return this.connections;
        }
    }

}
