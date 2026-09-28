using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class Cluster
    {
        protected Node[,] clusterStructure;
        protected Node clusterCentralNode;

        public Cluster(Node centralNode)
        {
            this.clusterCentralNode = centralNode;
        }
    }
}
