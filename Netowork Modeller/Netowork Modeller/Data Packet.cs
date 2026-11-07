using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class DataPacket : PictureBox
    {
        PacketPathStack path;
        Node currentNode;
        Node nextNode;

        public DataPacket(Node startingNode)
        {
            path = new PacketPathStack();
            this.Width = 20;
            this.Height = 20;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Top = startingNode.Location.Y + 40;
            this.Left = startingNode.Location.X + 40;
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
            PacketPathStack pathToReturn = new PacketPathStack();
            pathToReturn = this.path;
            return pathToReturn; 
        }
    }
}
