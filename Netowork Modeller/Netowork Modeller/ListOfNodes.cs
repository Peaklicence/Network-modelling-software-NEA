using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class ListOfNodes
    {
        private Node[] nodes;
        private int connectedNodes = 0;

        public ListOfNodes(int maxNodes)
        {
            this.nodes = new Node[maxNodes];
            nodes.Clone();
        }


        public void SortList()
        {

        }

        public string AddNode(Node node)
        {
            //add the position of the connection
            //change to have connections stay in the position assigned
            if (connectedNodes < nodes.Length)
            {
                connectedNodes++;
                nodes[connectedNodes - 1] = node;
                return "connected";
            }
            else { return "connections full"; }
        }

        public string RemoveNode(Node node)
        {
            //Could be more efficient
            for (int i = 0; i < connectedNodes; i++)
            {
                if (nodes[i] == node)
                {
                    int index = i;
                    for (int j = index; j < nodes.Length - 1; j++)
                    {
                        nodes[j] = nodes[j + 1];
                    }
                    connectedNodes--;
                    return "removed";
                }
            }
            return "node not found";
        }

        public Node[] GetNodes()
        {
            return nodes;
        }
    }
}

