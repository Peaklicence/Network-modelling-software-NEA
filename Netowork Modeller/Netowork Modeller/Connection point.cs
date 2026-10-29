using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Netowork_Modeller
{
    internal class ConnectionPoint : PictureBox
    {
        private int rotationalIndex;
        private Node parentNode;
        private bool connectionInUse = false;
        private string connectionEnd;
        private int connectionPositionInList;

        public ConnectionPoint(int rotationalIndex, Node parentNode)
        {
            this.rotationalIndex = rotationalIndex;
            this.parentNode = parentNode;
        }

        public int GetRotationalIndex()
        {
            return this.rotationalIndex;
        }

        public Node GetParentNode()
        {
            return this.parentNode;
        }

        public void SetConnectionUse(bool use)
        {
            this.connectionInUse = use;
        }
        public bool GetConnectionStatus()
        {
            return this.connectionInUse;
        }

        public void SetConnectionEnd(string connectionEnd)
        {
            this.connectionEnd = connectionEnd;
        }
        public string GetConnectionEnd()
        {
            return this.connectionEnd;
        }
        
        public void SetConnectionListPosition(int position)
        {
            this.connectionPositionInList = position;
        }
        public int GetConnectionListPosition()
        {
            return this.connectionPositionInList;
        }
    }
}
