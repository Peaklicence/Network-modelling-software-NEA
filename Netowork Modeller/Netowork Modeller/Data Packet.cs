using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class DataPacket : PictureBox
    {
        PacketPathStack path;
        Node currentNode;
        Node nextNode;

        public DataPacket()
        {
            path = new PacketPathStack();
        }

        public void NextTraversal()
        {
            this.nextNode = path.Pop();
            if (this.nextNode == null)
            {
                TerminatePackage();
            }
            NextTraversal();
        }

        private void TerminatePackage()
        {
            this.Dispose();
        }

        public void AddNodeToTraverse(Node node)
        {
            path.Push(node);
        }

        public PacketPathStack GetWholeStackForDrawPath()
        {
            return path; 
        }
    }
}
