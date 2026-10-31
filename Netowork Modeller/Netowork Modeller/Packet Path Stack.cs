using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class PacketPathStack
    {
        private Node[] nodeStack;

        public PacketPathStack()
        {
            nodeStack = new Node[0];
        }

        public void Push(Node newNode)
        {
            Array.Resize(ref nodeStack, nodeStack.Length + 1);
            nodeStack[nodeStack.Length - 1] = newNode;
        }

        public Node Pop()
        {
            if (nodeStack.Length != 0)
            {
                Node poppedNode = nodeStack[nodeStack.Length - 1];
                Array.Resize(ref nodeStack, nodeStack.Length - 1);
                return poppedNode;
            }
            return null;
        }
    }
}
