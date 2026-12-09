using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class DataPacket : PictureBox
    {
        private PacketPathStack path;
        private PacketPathConnectionStack connectionPath;
        private Connection currentConnection;
        private Node currentStartNode;
        private Point nodeMoveStartPoint;
        private Point connectionMoveStartPoint;
        private Point connectionMoveEndPoint;
        private Point nodeMoveEndPoint;
        private string positionInTraversal;
        private int distanceEachTick = 3;
        private int distanceOnTraversal;
        private double stepsOnTraversal;

        public DataPacket(Node startingNode)
        {
            Random random = new Random();
            path = new PacketPathStack();
            connectionPath = new PacketPathConnectionStack();
            currentConnection = null;
            this.Width = 20;
            this.Height = 20;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.Top = startingNode.Location.Y + 40;
            this.Left = startingNode.Location.X + 40;
            nodeMoveStartPoint = new Point(0,0);
            nodeMoveEndPoint = new Point(0,0);
            connectionMoveStartPoint = new Point(0,0);
            connectionMoveEndPoint = new Point(0,0);
            positionInTraversal = "";
            int rBackColour = random.Next(0,255);
            int gBackColour = random.Next(0, 255);
            int bBackColour = random.Next(0, 255);
            this.BackColor = Color.FromArgb(rBackColour, gBackColour, bBackColour);
        }

        public void TerminatePackage()
        {
            this.Dispose();
        }

        public void AddNodeToTraverse(Node node)
        {
            path.Push(node);
        }

        public void AddConnectionToTraversal(Connection connection)
        {
            connectionPath.Push(connection);
        }

        public PacketPathStack GetWholeStackForDrawPath()
        {
            PacketPathStack pathToReturn = new PacketPathStack();
            pathToReturn = this.path;
            return pathToReturn; 
        }

        public bool TraverseConnection()
        {
            try
            {
                if (currentConnection.CheckIfDeleted() == true)
                {
                    TerminatePackage();
                }
                int xDirection = -1;
                int yDirection = -1;
                if (positionInTraversal == "start")
                {
                    if (distanceOnTraversal >= stepsOnTraversal)
                    {
                        if (currentConnection.CheckIfRelaying() == null)
                        {
                            currentConnection.SetConnectionUsage(this);
                            this.Left = connectionMoveStartPoint.X;
                            this.Top = connectionMoveStartPoint.Y;
                            stepsOnTraversal = Math.Sqrt(Math.Pow(connectionMoveStartPoint.X - connectionMoveEndPoint.X, 2) + Math.Pow(connectionMoveStartPoint.Y - connectionMoveEndPoint.Y, 2)) / distanceEachTick;
                            distanceOnTraversal = 0;
                            positionInTraversal = "middle";
                        }
                    }
                    else
                    {
                        if (nodeMoveStartPoint.Y < connectionMoveStartPoint.Y)
                        {
                            yDirection = 1;
                        }
                        if (nodeMoveStartPoint.X < connectionMoveStartPoint.X)
                        {
                            xDirection = 1;
                        }
                        distanceOnTraversal++;
                        if (nodeMoveStartPoint.Y == connectionMoveStartPoint.Y)
                        {
                            this.Left = nodeMoveStartPoint.X + distanceOnTraversal * distanceEachTick * xDirection;
                        }
                        else if (nodeMoveStartPoint.X == connectionMoveStartPoint.X)
                        {
                            this.Top = nodeMoveStartPoint.Y + distanceOnTraversal * distanceEachTick * yDirection;
                        }
                        else
                        {
                            double distanceX = -distanceOnTraversal * ((nodeMoveStartPoint.X - connectionMoveStartPoint.X) / stepsOnTraversal);
                            this.Left = nodeMoveStartPoint.X + Convert.ToInt32(distanceX);
                            double distanceY = -distanceOnTraversal * ((nodeMoveStartPoint.Y - connectionMoveStartPoint.Y) / stepsOnTraversal);
                            this.Top = nodeMoveStartPoint.Y + Convert.ToInt32(distanceY);
                        }
                    }
                }
                else if (positionInTraversal == "middle")
                {
                    if (currentConnection.CheckIfRelaying() == this)
                    {
                        if (distanceOnTraversal >= stepsOnTraversal)
                        {
                            this.Left = connectionMoveEndPoint.X;
                            this.Top = connectionMoveEndPoint.Y;
                            stepsOnTraversal = Math.Sqrt(Math.Pow(connectionMoveEndPoint.X - nodeMoveEndPoint.X, 2) + Math.Pow(connectionMoveEndPoint.Y - nodeMoveEndPoint.Y, 2)) / distanceEachTick;
                            distanceOnTraversal = 0;
                            positionInTraversal = "end";
                            currentConnection.MakeCurrentPacketNull();
                        }
                        else
                        {
                            if (connectionMoveStartPoint.Y < connectionMoveEndPoint.Y)
                            {
                                yDirection = 1;
                            }
                            if (connectionMoveStartPoint.X < connectionMoveEndPoint.X)
                            {
                                xDirection = 1;
                            }
                            distanceOnTraversal++;
                            if (connectionMoveStartPoint.Y == connectionMoveEndPoint.Y)
                            {
                                this.Left = connectionMoveStartPoint.X + distanceOnTraversal * distanceEachTick * xDirection;
                            }
                            else if (connectionMoveStartPoint.X == connectionMoveEndPoint.X)
                            {
                                this.Top = connectionMoveStartPoint.Y + distanceOnTraversal * distanceEachTick * yDirection;
                            }
                            else
                            {
                                double distanceX = -distanceOnTraversal * ((connectionMoveStartPoint.X - connectionMoveEndPoint.X) / stepsOnTraversal);
                                this.Left = connectionMoveStartPoint.X + Convert.ToInt32(distanceX);
                                double distanceY = -distanceOnTraversal * ((connectionMoveStartPoint.Y - connectionMoveEndPoint.Y) / stepsOnTraversal);
                                this.Top = connectionMoveStartPoint.Y + Convert.ToInt32(distanceY);
                                //Debug.WriteLine($"Unrounded packet coordinates: {distanceX + connectionMoveStartPoint.X}, {distanceY + connectionMoveStartPoint.Y}");
                            }
                            /*
                            Debug.WriteLine($"Packet coordinated: {this.Left}, {this.Top}");
                            Debug.WriteLine($"distanceOnTraversal: {distanceOnTraversal}");
                            Debug.WriteLine($"Length of treversal: {stepsOnTraversal}");
                            Debug.WriteLine($"Delta X: {connectionMoveStartPoint.X - connectionMoveEndPoint.X}");
                            Debug.WriteLine($"Delta Y: {connectionMoveStartPoint.Y - connectionMoveEndPoint.Y}");
                            Debug.WriteLine("");
                            */
                        }
                        
                    }
                }
                else if (positionInTraversal == "end")
                {
                    if (distanceOnTraversal >= stepsOnTraversal)
                    {
                        return true;
                    }
                    else
                    {
                        if (connectionMoveEndPoint.Y < nodeMoveEndPoint.Y)
                        {
                            yDirection = 1;
                        }
                        if (connectionMoveEndPoint.X < nodeMoveEndPoint.X)
                        {
                            xDirection = 1;
                        }
                        distanceOnTraversal++;
                        if (connectionMoveEndPoint.Y == nodeMoveEndPoint.Y)
                        {
                            this.Left = connectionMoveEndPoint.X + distanceOnTraversal * distanceEachTick * xDirection;
                        }
                        else if (connectionMoveEndPoint.X == nodeMoveEndPoint.X)
                        {
                            this.Top = connectionMoveEndPoint.Y + distanceOnTraversal * distanceEachTick * yDirection;
                        }
                        else
                        {
                            double distanceX = -distanceOnTraversal * ((connectionMoveEndPoint.X - nodeMoveEndPoint.X) / stepsOnTraversal);
                            this.Left = connectionMoveEndPoint.X + Convert.ToInt32(distanceX);
                            double distanceY = -distanceOnTraversal * ((connectionMoveEndPoint.Y - nodeMoveEndPoint.Y) / stepsOnTraversal);
                            this.Top = connectionMoveEndPoint.Y + Convert.ToInt32(distanceY);
                        }
                    }
                }
            }
            catch
            {
                this.TerminatePackage();
            }
            return false;
        }

        public void SetPointsForNextTraversal()
        {
            try
            {
                currentConnection = connectionPath.Pop();
                currentStartNode = path.Pop();
                ResetPacketMovements();
                
                positionInTraversal = "start";
                stepsOnTraversal = Math.Sqrt(Math.Pow(nodeMoveStartPoint.X - connectionMoveStartPoint.X, 2) + Math.Pow(nodeMoveStartPoint.Y - connectionMoveStartPoint.Y, 2)) / distanceEachTick;
                this.Left = nodeMoveStartPoint.X;
                this.Top = nodeMoveStartPoint.Y;
                distanceOnTraversal = 0;
                
            }
            catch
            {
                this.TerminatePackage();
            }
        }

        public void ResetPacketMovements()
        {
            try
            {
                Node startNode = currentStartNode;
                Connection connection = currentConnection;
                int moveStartIndex = 0;
                int moveEndIndex = 1;
                if (connection.GetConnectionEnds()[1].GetID() == startNode.GetID())
                {
                    moveStartIndex = 1;
                    moveEndIndex = 0;
                }
                ConnectionPoint[] connectionPoints = connection.GetConnectionPoints();
                connectionMoveStartPoint.X = connectionPoints[moveStartIndex].Location.X - 5;
                connectionMoveStartPoint.Y = connectionPoints[moveStartIndex].Location.Y - 5;
                connectionMoveEndPoint.X = connectionPoints[moveEndIndex].Location.X - 5;
                connectionMoveEndPoint.Y = connectionPoints[moveEndIndex].Location.Y - 5;
                Node[] nodes = connection.GetConnectionEnds();
                nodeMoveStartPoint.X = nodes[moveStartIndex].Location.X + 40;
                nodeMoveStartPoint.Y = nodes[moveStartIndex].Location.Y + 40;
                nodeMoveEndPoint.X = nodes[moveEndIndex].Location.X + 40;
                nodeMoveEndPoint.Y = nodes[moveEndIndex].Location.Y + 40;
                /*
                Debug.WriteLine($"connectionMoveStartPoint: {connectionMoveStartPoint.X}, {connectionMoveStartPoint.Y}");
                Debug.WriteLine($"connectionMoveEndPoint: {connectionMoveEndPoint.X}, {connectionMoveEndPoint.Y}");
                */
                switch(positionInTraversal)
                {
                    case "start": stepsOnTraversal = Math.Sqrt(Math.Pow(nodeMoveStartPoint.X - connectionMoveStartPoint.X, 2) + Math.Pow(nodeMoveStartPoint.Y - connectionMoveStartPoint.Y, 2)) / distanceEachTick; break;
                    case "middle": stepsOnTraversal = Math.Sqrt(Math.Pow(connectionMoveStartPoint.X - connectionMoveEndPoint.X, 2) + Math.Pow(connectionMoveStartPoint.Y - connectionMoveEndPoint.Y, 2)) / distanceEachTick; break;
                    case "end": stepsOnTraversal = Math.Sqrt(Math.Pow(connectionMoveEndPoint.X - nodeMoveEndPoint.X, 2) + Math.Pow(connectionMoveEndPoint.Y - nodeMoveEndPoint.Y, 2)) / distanceEachTick; break;
                }
            }
            catch
            {
                this.TerminatePackage();
            }
        }

        public Connection GetCurrentConnection()
        {
            return currentConnection;
        }
    }
}
