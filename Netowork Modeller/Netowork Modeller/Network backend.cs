using System;
using System.Collections.Generic;
using System.Linq;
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
        private ListOfNodes[] adjacencyList = new ListOfNodes[0];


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
            return newNode;
        }
        public void RemoveNode(int nodeIP)
        {
            // remove all connections from the node when deleted
            int index = 0;
            for (int i = 0; i < nodes.Length; i++)
            {
                if (nodes[i].GetIP() == nodeIP)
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
        }

        // Might remove as won't impact the performance much
        public void GroupCluster()
        {

        }
        public void UngroupCluster()
        {

        }
        // Might remove as won't impact the performance much

        private void ConstructAdjacencyList()
        {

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
    }

}
