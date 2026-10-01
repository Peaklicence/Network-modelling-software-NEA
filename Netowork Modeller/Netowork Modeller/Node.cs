using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class Node : PictureBox
    {
        private int Xposition;
        private int Yposition;
        
        private int[] IPAddress;
        private string nodeType;
        private ListOfNodes connectedNodes;
        private double trafficChancePerSecond;
        private int connectionPoints;


        public Node(int[] IPaddress, string nodeType, int xPos, int yPos)
        {
            this.IPAddress = (int[])IPaddress.Clone();
            switch (nodeType)
            {
                case "server": SetToServer(); break;
                case "router": SetToRouter(); break;
                default: SetToDefault(); break;
            }
            connectedNodes = new ListOfNodes(this.connectionPoints);
            ConstructNodeImage(yPos, xPos);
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

        public int[] GetIP()
        {
            return this.IPAddress;
        }

        public string GetIPAsString()
        {
            string IPAsString = Convert.ToString(this.IPAddress[0]) + "." + Convert.ToString(this.IPAddress[1]) + "." + Convert.ToString(this.IPAddress[2]) + "." + Convert.ToString(this.IPAddress[3]);
            return IPAsString;
        }

        public string GetNodeType()
        {
            string nodeType = this.nodeType;
            return nodeType;
        }

        public void AddConnection(Node connectedNode)
        {
            connectedNodes.AddNode(connectedNode);
        }

        public void RemoveConnection(Node connectedNode)
        {
            connectedNodes.RemoveNode(connectedNode);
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
            this.Left = this.Yposition - 50;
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
    }
}
