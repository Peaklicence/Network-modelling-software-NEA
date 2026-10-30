//Add inheritance for different node types

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class Node : PictureBox
    {
        private int Xposition;
        private int Yposition;
        private int[,] connectionPositions;
        private ConnectionPoint[] radialConnectionPoints;
        
        private int IPAddress;
        private string nodeType;
        private ListOfNodes connectedNodes;
        private ListOfConnections connections;
        private double trafficChancePerSecond;
        private int connectionPoints;


        public Node(int IPaddress, string nodeType, int xPos, int yPos)
        {
            this.IPAddress = IPaddress;
            switch (nodeType)
            {
                case "server": SetToServer(); break;
                case "router": SetToRouter(); break;
                default: SetToDefault(); break;
            }
            connectedNodes = new ListOfNodes(this.connectionPoints);
            connections = new ListOfConnections(this.connectionPoints);
            ConstructNodeImage(yPos, xPos);
            this.connectionPositions = new int[2, connectionPoints];
            ConstructRadialConnections();
            radialConnectionPoints = new ConnectionPoint[connectionPoints];

        }
        private void SetToDefault()
        {
            this.nodeType = "default";
            this.trafficChancePerSecond = 0.1;
            this.connectionPoints = 2;
        }
        private void SetToServer()
        {
            this.nodeType = "server";
            this.trafficChancePerSecond = 0.5;
            this.connectionPoints = 4;
        }
        private void SetToRouter()
        {
            this.nodeType = "router";
            this.trafficChancePerSecond = 0;
            this.connectionPoints = 8;
        }

        public int GetIP()
        {
            return this.IPAddress;
        }

        public string GetIPAsString()
        {
            string IPAsString = Convert.ToString(this.IPAddress);
            return IPAsString;
        }

        public string GetNodeType()
        {
            string nodeType = this.nodeType;
            return nodeType;
        }

        public void AddConnection(Node connectedNode, Connection connection, int radialConnectionPoint)
        {
            connectedNodes.AddNode(connectedNode, radialConnectionPoint);
            connections.AddConnection(connection, radialConnectionPoint);
        }

        public void RemoveConnection(Node removingNode, Connection removingConnection)
        {
            connectedNodes.RemoveNode(removingNode);
            connections.RemoveConnection(removingConnection);
        }

        public Node[] GetConnections()
        {
            return connectedNodes.GetNodes();
        }

        private void ConstructNodeImage(int xPos, int yPos)
        {
            this.Yposition = yPos;
            this.Xposition = xPos;
            this.Height = 100;
            this.Width = 100;
            this.Top = this.Xposition - 50;
            this.Left = this.Yposition-82;
            this.BorderStyle = BorderStyle.FixedSingle;
            // Set image
        }

        public int GetXPos()
        {
            return this.Xposition;
        }
        public int GetYPos()
        {
            return this.Yposition;
        }

        public void SetXPos(int xPos)
        {
            this.Xposition = xPos;
        }
        public void SetYPos(int yPos)
        {
            this.Yposition = yPos;
        }

        private void ConstructRadialConnections()
        {
            double seperationAngle = (2*(Math.PI)) / this.connectionPoints;
            for (int i = 0; i < this.connectionPoints; i++)
            {
                int xOffset = 50;
                int yOffset = 50;
                double currentAngle = i * seperationAngle;
                xOffset += Convert.ToInt32(100 * (Math.Sin(currentAngle)));
                yOffset += Convert.ToInt32(100 * (Math.Cos(currentAngle)));
                connectionPositions[0, i] = xOffset;
                connectionPositions[1, i] = yOffset;
                //Debug.WriteLine($"X offset: {xOffset}, Y offset: {yOffset}");
            }
        }

        public int[,] GetRadialConnections()
        {
            return connectionPositions;
        }

        public ConnectionPoint[] GetRadialConnectionPoints()
        {
            return this.radialConnectionPoints;
        }
        public void AddRadialConnectionPoint(ConnectionPoint connectionPoint, int index)
        {
            radialConnectionPoints[index] = connectionPoint;
        }

        public Connection[] GetListOfConnections()
        {
            return this.connections.GetConnections();
        }

        public void RemoveAllConnectionsForDeletion()
        {
            connections.RemoveAllConnectionsForDeletion();
        }
    }
}
