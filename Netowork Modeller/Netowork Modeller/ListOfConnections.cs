using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Netowork_Modeller
{
    internal class ListOfConnections
    {
        private Connection[] connections;
        private int currentConnections = 0;

        public ListOfConnections(int maxConnections)
        {
            this.connections = new Connection[maxConnections];
            connections.Clone();
        }

        public string AddConnection(Connection connection, int radialPosition)
        {
            //add the position of the connection
            if (connections[radialPosition] == null)
            {
                connections[radialPosition] = connection;
                return "connected";
            }
            else { return "connection in use"; }
        }
        public string RemoveConnection(int radialPosition)
        {
            connections[radialPosition] = null;
            return "removed";
        }

        public Connection[] GetConnections()
        {
            return connections;
        }
    }
}
