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
        private Point nodeMoveStartPoint;
        private Point connectionMoveStartPoint;
        private Point connectionMoveEndPoint;
        private Point nodeMoveEndPoint;
        private bool traversing;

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

        public void TerminatePackage()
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

        
        public string TraverseConnection()
        {
            return null;
            // Add the packet moving between position and storing the part of the traversal it is doing
        }

        private void SetPointsForNextTraversal(Connection connection, Node startNode)
        {
            try
            {
                int moveStartIndex = 0;
                int moveEndIndex = 1;
                if (connection.GetConnectionEnds()[1].GetID() == startNode.GetID())
                {
                    moveStartIndex = 1;
                    moveEndIndex = 0;
                }
                ConnectionPoint[] connectionPoints = connection.GetConnectionPoints();
                SetConnectionMoveStartAndEnd(connectionMoveStartPoint, moveStartIndex, connectionPoints);
                SetConnectionMoveStartAndEnd(connectionMoveEndPoint, moveEndIndex, connectionPoints);
                Node[] nodes = connection.GetConnectionEnds();
                SetNodeMoveStartAndEndPoints(nodeMoveStartPoint, moveEndIndex, nodes);
                SetNodeMoveStartAndEndPoints(nodeMoveEndPoint, moveEndIndex, nodes);
            }
            catch
            {
                this.TerminatePackage();
            }
        }
        private void SetConnectionMoveStartAndEnd(Point pointToSet, int moveIndex, ConnectionPoint[] connectionPoints)
        {
            pointToSet.X = connectionPoints[moveIndex].Location.X - 5;
            pointToSet.Y = connectionPoints[moveIndex].Location.Y - 5;
        }
        private void SetNodeMoveStartAndEndPoints(Point pointToSet, int moveIndex, Node[] nodes)
        {
            pointToSet.X = nodes[moveIndex].Location.X + 40;
            pointToSet.Y = nodes[moveIndex].Location.Y + 40;
        }
    }
}
