using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace NetworkClasses
{
    internal class ListOfNodes
    {
        private Node[] nodes;
        private int connectedNodes = 0;

        public ListOfNodes(int maxNodes)
        {
            this.nodes = new Node[maxNodes];
        }


        public void SortList()
        {
            
        }

        public string AddNode(Node node)
        {
            if (connectedNodes == nodes.Length)
            {
                connectedNodes++;
                nodes[connectedNodes -1] = node;
                return "connected";
            }
            else { return "connections full"; }
        }

        public void RemoveNode(int index)
        {
            for (int i = index; i < nodes.Length - 1; i++)
            {
                nodes[i] = nodes[i + 1];
            }
            connectedNodes--;
        }

        public Node[] GetNodes()
        {
            return nodes;
        }
    }
}
