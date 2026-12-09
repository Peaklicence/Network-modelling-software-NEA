using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class Connection
    {
        private int connectionID;
        private bool[] trafficGoingTo;
        private Node[] connectedNodes = new Node[2];
        private ConnectionPoint[] connections = new ConnectionPoint[2];
        private double weight;
        private DataPacket currentDataPacket;
        private bool deleted;


        public Connection(int connectionID, Node[] connectedNodes, ConnectionPoint[] connectionEnds)
        {
            this.connectionID = connectionID;
            this.connectedNodes = (Node[])connectedNodes.Clone();
            this.connections = (ConnectionPoint[])connectionEnds.Clone();
            this.trafficGoingTo = new bool[2];
            this.trafficGoingTo[0] = false;
            this.trafficGoingTo[1] = false;
            this.connections = connectionEnds;
            this.currentDataPacket = null;
            this.deleted = false;
            CalculateWeight();
        }

        public Node[] GetConnectionEnds()
        {
            return this.connectedNodes;
        }

        public void CalculateWeight()
        {
            int xWeight = (connections[0].Location.X - connections[1].Location.X);
            int yWeight = (connections[0].Location.Y - connections[1].Location.Y);
            xWeight = (int)Math.Pow(xWeight, 2);
            yWeight = (int)Math.Pow(yWeight, 2);
            this.weight = (double)Math.Sqrt(xWeight + yWeight);
        }
        public double GetWeight()
        {
            return this.weight;
        }

        public ConnectionPoint[] GetConnectionPoints()
        {
            return this.connections;
        }

        public int GetConnectionID()
        {
            return this.connectionID;
        }

        public DataPacket CheckIfRelaying()
        {
            return currentDataPacket;
        }

        public void SetConnectionUsage(DataPacket newPacket)
        {
            Debug.WriteLine($"Current data packet on connection: {newPacket.GetHashCode()}");
            this.currentDataPacket = newPacket;
        }

        public void MakeCurrentPacketNull()
        {
            this.currentDataPacket = null;
        }

        public bool CheckIfDeleted()
        {
            return this.deleted;
        }

        public void MakeDeleted()
        {
            this.deleted = true;
        }
    }
}
