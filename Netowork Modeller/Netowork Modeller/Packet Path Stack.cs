using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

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
            Debug.WriteLine($"Node pushed: {newNode.GetID()}");
        }

        public Node Pop()
        {
            Debug.WriteLine($"nodeStack length: {nodeStack.Length}");
            if (nodeStack.Length != 0)
            {
                Node poppedNode = nodeStack[nodeStack.Length - 1];
                Array.Resize(ref nodeStack, nodeStack.Length - 1);
                Debug.WriteLine($"Popped node: {poppedNode.GetID()}");
                return poppedNode;
            }
            Debug.WriteLine($"Returned null");
            return null;
        }
    }
}
