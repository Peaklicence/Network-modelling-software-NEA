using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class PacketPathConnectionStack
    {
        private Connection[] connections;

        public PacketPathConnectionStack()
        {
            connections = new Connection[0];
        }

        public void Push(Connection newConnection)
        {
            Array.Resize(ref connections, connections.Length + 1);
            connections[connections.Length - 1] = newConnection;
        }

        public Connection Pop()
        {
            Debug.WriteLine($"nodeStack length: {connections.Length}");
            if (connections.Length != 0)
            {
                Connection poppedConnection = connections[connections.Length - 1];
                Array.Resize(ref connections, connections.Length - 1);
                return poppedConnection;
            }
            Debug.WriteLine($"Returned null");
            return null;
        }
    }
}
