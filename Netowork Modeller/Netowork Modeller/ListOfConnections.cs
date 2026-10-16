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

        public string AddConnection(Connection connection)
        {
            //add the position of the connection
            if (currentConnections < connections.Length)
            {
                currentConnections++;
                connections[currentConnections - 1] = connection;
                return "connected";
            }
            else { return "connections full"; }
        }
        public string RemoveConnection(Connection connection)
        {
            //Could be more efficient
            //Change to have connections stay in the position assigned
            for (int i = 0; i < currentConnections; i++)
            {
                if (connections[i] == connection)
                {
                    int index = i;
                    for (int j = index; j < connections.Length - 1; j++)
                    {
                        connections[j] = connections[j + 1];
                    }
                    currentConnections--;
                    return "removed";
                }
            }
            return "connection not found";
        }

        public Connection[] GetConnections()
        {
            return connections;
        }
    }
}
