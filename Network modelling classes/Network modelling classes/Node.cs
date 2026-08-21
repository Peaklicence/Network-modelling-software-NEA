using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkClasses
{
    internal class Node : Network
    {
        public int[] IPAddress = new int[4];
        public string nodeType = "default";
        private Node[] connectedNodes = new Node[0];
        private double trafficChancePerSecond = 0.1;


        public Node(int[] IPaddress, string nodeType)
        {
            this.IPAddress = IPaddress;
            this.nodeType = nodeType;
            
        }



        private void FindConnectedNodes()
        {

        }

        private void SendTraffic()
        {
            
        }

        private void RelayTraffic()
        {

        }
    }
}
