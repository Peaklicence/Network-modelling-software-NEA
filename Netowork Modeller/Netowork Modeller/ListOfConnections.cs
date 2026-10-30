using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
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
        public string RemoveConnection(Connection connection)
        {
            for (int i = 0; i < connections.Length; i++)
            {
                if (connections[i] == connection)
                {
                    connections[i] = null;
                    return "removed";
                }
            }
            return "failed to remove";
        }

        public Connection[] GetConnections()
        {
            return connections;
        }

        public void RemoveAllConnectionsForDeletion()
        {
            Array.Resize(ref connections, 0);
        }
    }
}
