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

        public ListOfNodes(int maxNodes)
        {
            this.nodes = new Node[maxNodes];
            nodes.Clone();
        }


        public void SortList()
        {

        }

        public string AddNode(Node node, int radialPosition)
        {
            if (nodes[radialPosition] == null)
            {
                nodes[radialPosition] = node;
                return "connected";
            }
            else { return "connection in use"; }
        }

        public string RemoveNode(int radialPosition)
        {
            nodes[radialPosition] = null;
            return "removed";
        }

        public Node[] GetNodes()
        {
            return nodes;
        }
    }
}

