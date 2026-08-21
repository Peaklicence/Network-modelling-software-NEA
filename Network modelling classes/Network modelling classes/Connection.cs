using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkClasses
{
    internal class Connection : Network
    {
        public bool hasTraffic = false;
        public int connectionID;
        private bool[] trafficGoingTo = new bool[2];
        private Node[] connectedNodes = new Node[2];


        public Connection(int connectionID, Node[] connectedNodes)
        {
            this.connectionID = connectionID;
            this.connectedNodes = connectedNodes;
            this.trafficGoingTo[0] = false;
            this.trafficGoingTo[1] = false;
        }


        private void RelayTraffic()
        {

        }
    }
}
