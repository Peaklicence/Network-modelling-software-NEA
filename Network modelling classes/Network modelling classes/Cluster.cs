using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetworkClasses
{
    internal class Cluster : Network
    {
        protected Node[,] clusterStructure;
        protected Node clusterCentralNode;

        public Cluster(Node centralNode)
        {
            this.clusterCentralNode = centralNode;
        }



        
    }
}
