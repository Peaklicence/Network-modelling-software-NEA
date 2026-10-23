using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class Connection
    {
        public bool hasTraffic = false;
        public int connectionID;
        private bool[] trafficGoingTo;
        private Node[] connectedNodes = new Node[2];


        public Connection(int connectionID, Node[] connectedNodes)
        {
            this.connectionID = connectionID;
            this.connectedNodes = (Node[])connectedNodes.Clone();
            this.trafficGoingTo = new bool[2];
            this.trafficGoingTo[0] = false;
            this.trafficGoingTo[1] = false;
        }

        private void RelayTraffic()
        {

        }

        public Node[] GetConnectionEnds()
        {
            return this.connectedNodes;
        }
    }
}
